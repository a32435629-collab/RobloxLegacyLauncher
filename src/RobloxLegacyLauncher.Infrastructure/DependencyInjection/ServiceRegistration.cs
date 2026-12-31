using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Networking;
using RobloxLegacyLauncher.Core.Parsing;
using RobloxLegacyLauncher.Core.Services;
using RobloxLegacyLauncher.Infrastructure.FileSystem;

namespace RobloxLegacyLauncher.Infrastructure.DependencyInjection;

public sealed record LauncherServices(
    IDeployHistoryService DeployHistory,
    IBuildFinder BuildFinder,
    IBuildMetadataService Metadata,
    IDownloadService Downloads,
    IIntegrityService Integrity,
    ILocalStorageService Storage,
    ILegacyArchiveService LegacyArchive,
    PathProvider Paths,
    DirectoryManager Directories);

public static class ServiceRegistration
{
    public static LauncherServices Create(HttpClient? httpClient = null, string? dataDirectory = null)
    {
        var http = httpClient ?? new HttpClient(RobloxHttpClient.CreateHandler(), disposeHandler: true)
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
        if (!http.DefaultRequestHeaders.UserAgent.Any())
            http.DefaultRequestHeaders.UserAgent.ParseAdd("RobloxLegacyLauncher/0.2");
        var parser = new DeployHistoryParser();
        var history = new DeployHistoryService(http, parser);
        var archive = new LegacyArchiveService(http);
        var paths = new PathProvider(dataDirectory);
        var directories = new DirectoryManager(paths);
        directories.EnsureCreated();
        return new LauncherServices(history, new RobloxBuildFinder(history, archive),
            new BuildMetadataService(http, new BuildManifestParser()),
            new DownloadService(http), new IntegrityService(),
            new LocalStorageService(paths.Root), archive, paths, directories);
    }
}