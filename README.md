# Roblox Legacy Launcher

A Windows desktop launcher for discovering, downloading, verifying and managing archived Roblox Windows Player builds.

## Features

- Dark WPF desktop interface with custom title bar and Overview, Build Library, Downloads and Settings pages.
- Search the public Roblox deployment history archive: https://setup-rbxcdn.github.io/DeployHistory.txt
- Parse Roblox deployment records and select a build from search results.
- Fetch the build's \`rbxPkgManifest.txt\` package manifest.
- Download ZIP packages with a bounded three-worker queue and live transfer progress.
- Validate downloaded package sizes and MD5 checksums against the package manifest.
- Extract packages using Roblox package-to-directory mappings into a staging directory, then replace the local installation after the player executable is found.
- Save installed builds in the local library, launch them, or remove them.
- Store data under \`%LOCALAPPDATA%\\RobloxLegacyLauncher\`.
- Export deployment search results to text files.

## Install layout

- Package cache: \`%LOCALAPPDATA%\\RobloxLegacyLauncher\\downloads\\<deployment-id>\`
- Installed build: \`%LOCALAPPDATA%\\RobloxLegacyLauncher\\builds\\<deployment-id>\`
- Saved build metadata: \`%LOCALAPPDATA%\\RobloxLegacyLauncher\\builds.json\`

## Target build used during initial setup

- Channel: WindowsPlayer
- Deployment identifier: \`f4ef37727acd4f8a\`
- Date: 2024-02-08
- File version: \`0.611.0.6110429\`
- Git hash: \`2a9308e57b5d03a1bb6e00dffd2bac966cea0273\`

## Build

Requires the .NET 10 SDK and Windows desktop targeting support.

\`\`\`powershell
dotnet restore RobloxLegacyLauncher.sln
dotnet build RobloxLegacyLauncher.sln -c Release
dotnet test RobloxLegacyLauncher.sln -c Release
dotnet run --project src/RobloxLegacyLauncher/RobloxLegacyLauncher.csproj
\`\`\`

## Integrity notes

Roblox's package manifest publishes MD5 hashes and compressed/uncompressed sizes, not SHA-256 hashes. The launcher validates the downloaded archive's byte size and MD5 checksum against that manifest. MD5 detects accidental corruption but is not a modern cryptographic authenticity guarantee; the launcher does not claim otherwise. If a manifest cannot be retrieved, the legacy fallback package has no trusted checksum and is explicitly marked unverified.

The installer extracts the packages listed in the manifest into a version-specific directory. Roblox's package-specific extraction conventions can change over time; builds whose archives do not contain a recognizable player executable are rejected instead of being marked installed.

This is an unofficial community project and is not affiliated with Roblox Corporation. No Roblox binaries are committed to this repository.
