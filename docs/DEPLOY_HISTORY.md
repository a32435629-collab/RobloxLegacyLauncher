# Deploy history

Source: https://setup-rbxcdn.github.io/DeployHistory.txt

Target channel: WindowsPlayer.

The parser reads each non-empty line, filters by channel, then extracts the deployment GUID, four-part version, optional 40-character Git hash and optional timestamp. Duplicate deployment IDs are collapsed.

Search supports text present in the deployment record, including version numbers, deployment IDs and Git hashes. A parsed record is represented by RobloxBuild.

Package manifest URL: https://setup.rbxcdn.com/version-{deployment-id}-rbxPkgManifest.txt
Package URL: https://setup.rbxcdn.com/version-{deployment-id}-{package-name}

Historical target reference:
- Deployment ID: f4ef37727acd4f8a
- Version: 0.611.0.6110429
- Date: 2024-02-08
- Git hash: 2a9308e57b5d03a1bb6e00dffd2bac966cea0273