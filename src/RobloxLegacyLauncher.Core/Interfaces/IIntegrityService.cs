namespace RobloxLegacyLauncher.Core.Interfaces;

public interface IIntegrityService
{
    Task<string> ComputeSha256Async(string filePath, CancellationToken cancellationToken = default);
    Task<bool> VerifySha256Async(string filePath, string expectedSha256, CancellationToken cancellationToken = default);
    Task<string> ComputeMd5Async(string filePath, CancellationToken cancellationToken = default);
    Task<bool> VerifyMd5Async(string filePath, string expectedMd5, CancellationToken cancellationToken = default);
}