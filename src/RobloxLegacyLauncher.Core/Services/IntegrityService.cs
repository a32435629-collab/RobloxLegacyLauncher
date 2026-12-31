using System.Security.Cryptography;
using RobloxLegacyLauncher.Core.Interfaces;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class IntegrityService : IIntegrityService
{
    public async Task<string> ComputeSha256Async(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath)) throw new FileNotFoundException("File to hash was not found.", filePath);
        await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public async Task<bool> VerifySha256Async(string filePath, string expectedSha256, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(expectedSha256) || expectedSha256.Length != 64 || !expectedSha256.All(Uri.IsHexDigit)) return false;
        var actual = await ComputeSha256Async(filePath, cancellationToken);
        return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(actual), Convert.FromHexString(expectedSha256));
    }

    public async Task<string> ComputeMd5Async(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath)) throw new FileNotFoundException("File to hash was not found.", filePath);
        await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
        var hash = await MD5.HashDataAsync(stream, cancellationToken);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public async Task<bool> VerifyMd5Async(string filePath, string expectedMd5, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(expectedMd5) || expectedMd5.Length != 32 || !expectedMd5.All(Uri.IsHexDigit)) return false;
        var actual = await ComputeMd5Async(filePath, cancellationToken);
        return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(actual), Convert.FromHexString(expectedMd5));
    }
}