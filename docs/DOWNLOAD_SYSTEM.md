# Download system

1. Search deployment history and select a RobloxBuild.
2. Fetch {deployment-id}-rbxPkgManifest.txt from the Roblox setup CDN.
3. Parse the schema version and each four-line package record: filename, MD5, compressed size and decompressed size.
4. Download ZIP packages with a maximum of three concurrent transfers.
5. Write each transfer to a .partial file. Rename it only after transfer completion and compressed-size validation.
6. Verify the package MD5 before extraction.
7. Extract into a staging directory. Replace the final version directory only after a player executable is found.
8. Save build metadata in the local library.

Package cache: %LOCALAPPDATA%\\RobloxLegacyLauncher\\downloads\\<deployment-id>
Installed files: %LOCALAPPDATA%\\RobloxLegacyLauncher\\builds\\<deployment-id>

If the manifest is unavailable, the launcher may attempt the legacy RobloxApp.zip fallback. That fallback has no manifest checksum and is explicitly unverified. A failed download, checksum mismatch, or missing player executable prevents the build from being marked installed.

The installer maps each known package to its Roblox client directory (for example content\\textures, PlatformContent\\pc\\textures, ExtraContent\\models, shaders and ssl). Unknown package names are rejected rather than extracted into an incorrect directory.