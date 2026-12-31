# Roblox Legacy Launcher

A Windows desktop launcher for discovering, cataloguing and managing archived Roblox Windows Player builds.

## Current interface

- Dark WPF desktop interface with custom title bar and sidebar navigation.
- Overview, Build Library, Downloads and Settings sections.
- Live text search against the public Roblox deployment history archive:
  https://setup-rbxcdn.github.io/DeployHistory.txt
- Search by deployment hash, version string or other text present in the archive.
- Export matching deployment-history records to a local text file.
- Local application data directory under `%LOCALAPPDATA%\\RobloxLegacyLauncher`.
- Connection and search status feedback.

## Target build

- Channel: WindowsPlayer
- Deployment identifier: `f4ef37727acd4f8a`
- Date: 2024-02-08
- File version: `0.611.0.6110429`
- Git hash: `2a9308e57b5d03a1bb6e00dffd2bac966cea0273`

## Build

Requires the .NET 10 SDK and Windows desktop targeting support.

```powershell
dotnet restore RobloxLegacyLauncher.sln
dotnet build RobloxLegacyLauncher.sln -c Release
dotnet run --project src/RobloxLegacyLauncher/RobloxLegacyLauncher.csproj
```

## Scope and limitations

The current release implements the desktop shell, navigation, deployment-history lookup and local export. Actual Roblox package downloading, manifest parsing, file integrity verification, build installation and launching are not yet wired into the UI. No Roblox binaries are committed. This is an unofficial community project and is not affiliated with Roblox Corporation.
