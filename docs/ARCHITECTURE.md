# Architecture

The solution is divided into three runtime layers:

- RobloxLegacyLauncher: WPF presentation, custom dark shell, navigation, build search, install/launch actions and view models.
- RobloxLegacyLauncher.Core: build models, deployment-history parsing, package-manifest parsing, HTTP download, integrity verification, validation and local storage contracts.
- RobloxLegacyLauncher.Infrastructure: application paths, directory creation, JSON persistence, configuration and service composition.

## Main install flow

MainWindow -> IBuildFinder -> IDeployHistoryService -> DeployHistoryParser.
MainWindow -> IBuildMetadataService -> BuildManifestParser -> rbxPkgManifest.txt.
MainWindow -> IDownloadService -> DownloadService (up to three concurrent package transfers).
MainWindow -> IIntegrityService -> MD5 verification against package manifest.
MainWindow -> staged ZIP extraction -> package destination map -> local build directory.
MainWindow -> ILocalStorageService -> builds.json -> Process.Start.

## Persistence

Default application root: %LOCALAPPDATA%\\RobloxLegacyLauncher. Writes use temporary files and replacement to avoid partially-written JSON documents.

## UI architecture

The main window currently hosts the production navigation and install workflow directly. The Views folder contains reusable UserControls with matching view models for overview, library, downloads, settings and build details.