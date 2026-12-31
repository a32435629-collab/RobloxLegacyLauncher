namespace RobloxLegacyLauncher.Core.Interfaces;

public interface IIntegrityService
{
    Task<string> ComputeSha256Async(string filePath, CancellationToken cancellationToken = default);
    Task<bool> VerifySha256Async(string filePath, string expectedSha256, CancellationToken cancellationToken = default);
}