# API reference

## Core interfaces

- IBuildFinder.SearchAsync(query): search parsed deployment history.
- IDeployHistoryService.GetHistoryAsync(): retrieve deployment history.
- IBuildMetadataService.GetManifestAsync(versionGuid): retrieve and parse the Roblox package manifest.
- IBuildMetadataService.GetKnownPackages(versionGuid): legacy fallback package list.
- IDownloadService.DownloadAsync(package, destinationDirectory, progress, cancellationToken): stream a package to disk using a temporary file.
- IIntegrityService.VerifyMd5Async(path, expected): verify the package manifest checksum.
- IIntegrityService.VerifySha256Async(path, expected): verify a SHA-256 digest.
- ILocalStorageService: persist saved builds and launcher settings.

## Local storage

Default root: %LOCALAPPDATA%\\RobloxLegacyLauncher
- builds.json: saved build metadata.
- settings.json: launcher settings.
- downloads/: package cache.
- builds/: extracted client versions.

## UI workflow

MainWindow connects discovery, manifest retrieval, bounded package downloads, checksum verification, staged extraction, local library persistence and process launch.