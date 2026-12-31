# Windows Player build discovery

The Build Library combines several sources rather than treating one history file as complete:

- Official Roblox setup CDN: `https://setup.rbxcdn.com/DeployHistory.txt`
- Official setup CDN mirrors: Akamai and CacheFly
- Community mirror of the deployment history
- Roblox ClientSettings live endpoint for the current Windows Player deployment
- Community Windows Player archive index: `CedarCoder1/Roblox-Versions-Archive`

## Historical formats

Older deployment records use `Client` instead of `WindowsPlayer`. The parser maps legacy `Client` records to the Windows Player channel, extracts their deployment GUID and release timestamp, and reads a file version when one is present. When an old record has no file version, the UI displays its release date rather than inventing a version number.

The official history contains records reaching back to 2009, so the requested 2010-to-current range can be browsed from the same source. Current releases may use `version-hidden`; those rows do not contain a downloadable GUID and are not presented as installable builds until a real identifier can be resolved.

## Search and installation

An empty search query loads the full discovered Windows Player history. A non-empty query matches the raw history line, file version, deployment GUID or Git hash. A `version-` prefix is optional.

A history entry is not proof that its binary packages are still hosted. Before installation, the launcher requests the package manifest at:

`https://setup.rbxcdn.com/version-{deployment-id}-rbxPkgManifest.txt`

Package URLs follow:

`https://setup.rbxcdn.com/version-{deployment-id}-{package-name}`

The installer must treat missing manifests or packages as unavailable historical binaries; it must not silently substitute Studio or another release.

## Coverage limitation

The deployment history is a record of published deployments, not a guarantee that every historical package remains downloadable. Roblox has removed some older binaries from its deployment servers. The launcher can catalogue those records, but installation availability must be checked per deployment at download time.

Initial reference build:
- Channel: WindowsPlayer
- Deployment identifier: f4ef37727acd4f8a
- Date: 2024-02-08
- File version: 0.611.0.6110429
- Git hash: 2a9308e57b5d03a1bb6e00dffd2bac966cea0273
