# File integrity

The Roblox rbxPkgManifest.txt format provides an MD5 checksum and compressed/uncompressed byte sizes for each package. It does not provide SHA-256 package hashes.

The launcher checks:
- Downloaded byte count against the manifest compressed size.
- Downloaded archive MD5 against the manifest MD5.
- ZIP extraction success and presence of RobloxPlayerBeta.exe or RobloxPlayerLauncher.exe.

MD5 detects accidental corruption but is not collision-resistant and is not an authenticity guarantee. The launcher must not describe an MD5-checked file as cryptographically trusted. If the manifest is missing, the fallback package is marked unverified.

The Core integrity service also supports SHA-256 for local file hashing and stronger future integrity workflows.