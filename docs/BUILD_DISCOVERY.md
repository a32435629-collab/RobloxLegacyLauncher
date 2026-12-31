# Build discovery

The launcher reads the public deployment history at https://setup-rbxcdn.github.io/DeployHistory.txt.

Search matches deployment channel, version, deployment GUID and Git hash. Results are parsed into RobloxBuild models and can be selected in the Build Library.

The selected deployment GUID is used to fetch its package manifest from https://setup.rbxcdn.com/version-{deployment-id}-rbxPkgManifest.txt. Package URLs follow https://setup.rbxcdn.com/version-{deployment-id}-{package-name}.

Initial reference build:
- Channel: WindowsPlayer
- Deployment identifier: f4ef37727acd4f8a
- Date: 2024-02-08
- File version: 0.611.0.6110429
- Git hash: 2a9308e57b5d03a1bb6e00dffd2bac966cea0273