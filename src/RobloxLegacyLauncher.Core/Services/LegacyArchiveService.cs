using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Services;

/// <summary>
/// Reads the public RoBlonium h5ai archive. Archived releases are directory trees,
/// not Roblox deployment ZIPs, so they must be downloaded preserving their paths.
/// </summary>
public sealed class LegacyArchiveService(HttpClient httpClient) : ILegacyArchiveService
{
    private static readonly Uri ArchiveRoot = new("https://archive.roblonium.com/Client/Windows/RobloxApp/");
    private static readonly Regex Href = new(@"href\s*=\s*[""'](?<url>[^""']+)[""']", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex VersionId = new(@"(?i)^version-(?<id>[0-9a-f]{14,32})/?$",
        RegexOptions.Compiled);
    private readonly SemaphoreSlim _requests = new(8, 8);
    private IReadOnlyList<RobloxBuild>? _cache;

    public async Task<IReadOnlyList<RobloxBuild>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var builds = _cache ??= await DiscoverAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(query)) return builds;

        var term = query.Trim();
        return builds.Where(build =>
            build.Version.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            build.VersionGuid.Contains(term.Replace("version-", "", StringComparison.OrdinalIgnoreCase), StringComparison.OrdinalIgnoreCase) ||
            build.ArchiveUri?.AbsoluteUri.Contains(term, StringComparison.OrdinalIgnoreCase) == true ||
            build.RawLine.Contains(term, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    private async Task<IReadOnlyList<RobloxBuild>> DiscoverAsync(CancellationToken cancellationToken)
    {
        var found = new Dictionary<string, RobloxBuild>(StringComparer.OrdinalIgnoreCase);
        var queue = new Queue<(Uri Uri, int Depth)>();
        queue.Enqueue((ArchiveRoot, 0));
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // RoBlonium's tree is year / month / release / version-hash.
        // Depth is capped to avoid crawling unrelated content or unbounded trees.
        while (queue.Count > 0 && visited.Count < 5000)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var batch = new List<(Uri Uri, int Depth)>();
            while (queue.Count > 0 && batch.Count < 64)
            {
                var item = queue.Dequeue();
                if (item.Depth > 4 || !visited.Add(item.Uri.AbsoluteUri)) continue;
                batch.Add(item);
            }

            var pages = await Task.WhenAll(batch.Select(async item =>
            {
                try { return (item, Html: await GetPageAsync(item.Uri, cancellationToken)); }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
                catch { return (item, Html: string.Empty); }
            }));

            foreach (var page in pages)
            {
                if (string.IsNullOrEmpty(page.Html)) continue;
                foreach (var child in GetLinks(page.item.Uri, page.Html))
                {
                    var relative = Uri.UnescapeDataString(child.AbsolutePath[page.item.Uri.AbsolutePath.Length..]).Trim('/');
                    if (string.IsNullOrEmpty(relative) || relative == "..") continue;
                    var leaf = relative.Split('/').Last();
                    var match = VersionId.Match(leaf);
                    if (match.Success)
                    {
                        var id = match.Groups["id"].Value;
                        found[id] = new RobloxBuild
                        {
                            Channel = "WindowsPlayer · Archive",
                            Version = GetReleaseLabel(child, id),
                            VersionGuid = id,
                            ArchiveUri = child,
                            RawLine = "RoBlonium historical archive: " + child.AbsoluteUri
                        };
                        continue;
                    }

                    if (child.AbsolutePath.EndsWith("/", StringComparison.Ordinal) && page.item.Depth < 4)
                    {
                        // Only descend into year folders 2010+ and their descendants.
                        var path = child.AbsolutePath;
                        if (page.item.Depth == 0 &&
                            int.TryParse(leaf, out var year) && (year < 2010 || year > DateTime.UtcNow.Year))
                            continue;
                        queue.Enqueue((child, page.item.Depth + 1));
                    }
                }
            }
        }

        return found.Values.OrderBy(x => x.Version, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public async Task DownloadBuildAsync(RobloxBuild build, string destinationDirectory, CancellationToken cancellationToken = default)
    {
        if (build.ArchiveUri is null)
            throw new ArgumentException("The selected build is not an archived directory release.", nameof(build));

        if (Directory.Exists(destinationDirectory)) Directory.Delete(destinationDirectory, true);
        Directory.CreateDirectory(destinationDirectory);
        var pending = new Queue<(Uri Uri, string RelativePath, int Depth)>();
        pending.Enqueue((build.ArchiveUri, "", 0));
        var downloadedFiles = 0;

        while (pending.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var current = pending.Dequeue();
            if (current.Depth > 12 || downloadedFiles > 10000)
                throw new InvalidDataException("The archive directory exceeded the safety limits.");

            var html = await GetPageAsync(current.Uri, cancellationToken);
            var links = GetLinks(current.Uri, html);
            var tasks = new List<Task>();
            foreach (var link in links)
            {
                var name = Uri.UnescapeDataString(Path.GetFileName(link.AbsolutePath.TrimEnd('/')));
                if (string.IsNullOrWhiteSpace(name) || name is "." or "..") continue;
                var relative = Path.Combine(current.RelativePath, name);
                if (link.AbsolutePath.EndsWith("/", StringComparison.Ordinal))
                {
                    pending.Enqueue((link, relative, current.Depth + 1));
                    continue;
                }

                downloadedFiles++;
                if (downloadedFiles > 10000) throw new InvalidDataException("The archive contains too many files.");
                tasks.Add(DownloadFileAsync(link, Path.Combine(destinationDirectory, relative), cancellationToken));
            }
            await Task.WhenAll(tasks);
        }

        if (downloadedFiles == 0)
            throw new InvalidDataException("The selected historical archive directory contained no downloadable files.");
    }

    private async Task<string> GetPageAsync(Uri uri, CancellationToken cancellationToken)
    {
        await _requests.WaitAsync(cancellationToken);
        try
        {
            using var response = await httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        finally { _requests.Release(); }
    }

    private async Task DownloadFileAsync(Uri uri, string path, CancellationToken cancellationToken)
    {
        await _requests.WaitAsync(cancellationToken);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using var response = await httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();
            await using var input = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var output = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true);
            await input.CopyToAsync(output, cancellationToken);
        }
        finally { _requests.Release(); }
    }

    private static IEnumerable<Uri> GetLinks(Uri page, string html)
    {
        foreach (Match match in Href.Matches(html))
        {
            var value = HttpUtility.HtmlDecode(match.Groups["url"].Value);
            if (value is "." or "./" or "../" or "#") continue;
            if (!Uri.TryCreate(page, value, out var uri)) continue;
            if (!uri.Host.Equals(ArchiveRoot.Host, StringComparison.OrdinalIgnoreCase) ||
                !uri.AbsolutePath.StartsWith(ArchiveRoot.AbsolutePath, StringComparison.OrdinalIgnoreCase))
                continue;
            if (uri.Query.Length > 0 || uri.Fragment.Length > 0) continue;
            yield return uri;
        }
    }

    private static string GetReleaseLabel(Uri uri, string id)
    {
        var segments = uri.AbsolutePath.TrimEnd('/').Split('/');
        return segments.Length >= 2 ? segments[^2] : "Legacy " + id;
    }
}