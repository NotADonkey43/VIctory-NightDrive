# Night Drive launcher

The launcher uses the Night Drive runtime, based on SandBar `9d08a24f`. It does not include archive-backed texture streaming. Quality and Balanced use native DirectStorage without batching by default; sparse NVMe backing is a separate, optional memory setting.

## Getting started

1. Open Victory. If your game is not connected, select **Find my game…** and choose the folder containing `game_scarlett_master.exe`.
2. **Cut down on stutter** builds missing shaders and warms available recipes on your GPU. You can skip it and play immediately. When preparation finishes, Victory takes you back to Play.
3. Returning players can choose **Play now** or **Make it smoother**. **Activity → Open session logs** opens the logs for the last action.

Use **Quick setup** to choose a starting point for graphics. **Settings** groups controls by purpose. “Use recommended setting” leaves a setting at the build default. Text overrides are applied last except for launcher-managed paths and the dedicated memory and compatibility controls. To back out of a test, clear its override or use **Reset settings**; neither changes your saves or removes prepared files.

**Browse runtime settings** is a source index, not a list of supported player features. It includes experiment, command-line and diagnostics entries. A name appearing there does not mean the release uses it on Windows, or that it has an effect in Play. Keep those entries at default unless you know which code path consumes them. Game-owned options such as volume and audio output remain in the game or Windows. F1 still provides the in-game controls that need a running title, including the binding editor.

## First-time downloads

The first Play or graphics preparation downloads the required graphics and storage
components from Microsoft and NVIDIA. Victory checks the downloads and reuses them
on later runs. An internet connection is needed once unless files need repair.
If Windows needs the x64 Visual C++ Redistributable, Victory opens the official
Microsoft instructions on request. Install it, then try again.

## Build and package

From this checkout, run `pwsh -NoProfile -File tools/launcher/Build.ps1 -Output <existing-package-folder>` using the matching pinned runtime payload. Build generates the expert index from this checkout’s runtime source. A portable source folder may instead pass the packaged `settings.tsv` via `-Catalog` (the full Rust checkout is not bundled). The script requires the original launcher icon and does not build Rust or compile shaders.

**Runtime profile** switches between **Victory custom** and **SandBar defaults**. SandBar defaults uses upstream Play and F1 settings, including automatic working-set retention. It does not apply custom options, native batching, or sparse backing. Both profiles use shared saves and separate caches. This Quality launcher stores preferences in `launcher-victory-quality.xml` so the earlier Hydra launcher keeps its own settings. First start and Reset settings use the checked-in `Quality.xml`; Quick presets can restore Quality or the Balanced variant without touching saves or preparation options. The previous comparison profile is not modified. Both runtime profiles retain their respective 9d08a24f cache locations.

The release seeds recorded pipeline and shader-input books and usage lists from the previous session, not compiled shaders, host pipelines, or warm receipts. Warm reports driver preparation separately from the startup library. The library total covers loading and slow recipes, not the whole catalog. **Include everything Victory knows about** widens driver preparation and can take much longer. Unrecorded or unsupported recipes cannot be prewarmed. Keep Play and preparation on the same profile.

## Balanced baseline and pipeline backups

Balanced inherits Quality and changes only DLSS to Balanced, resolution to 1080p to 1440p, and texture share to 90%. Sparse NVMe backing is optional and off in both presets. It works independently of Hydra's batched refresh checks and longer remap history. Hydra's experimental texture discard skips file-backed pages, so enabling sparse backing can reduce the pages discard can reclaim; discard does not disable sparse backing.

Quality starts at 95% texture share, with 96% and 97% available. Victory custom always uses the proven Hydra refresh batching and longer remap history adapted from Hydra Stage 18. Texture discard stays off in Quality. Two legacy Expert entries are retained to match the captured settings; the runtime does not read them.

The typed settings in `Quality.xml` and `Balanced.xml` are applied to Play, shader preparation, pipeline warming and queue inspection. Sampled texture marks change the shader-cache key. `VICTORY_LOG=warning` preserves the tested filter literally; choose **Warnings and errors** for the standard `warn` filter or **Session details** for full startup/streaming stats.

**Smoother play → Advanced → Save shareable pack** exports a `.vrecipe` file: pipeline states, usage hints, sampler settings and shader hashes, not game shader containers or compiled binaries. **Add recipe pack** resolves the hashes against the selected local game installation and adds the recipes to an empty catalog. Then choose **Reduce stutter**. Packs are tied to the game executable fingerprint and cannot overwrite an established catalog. Missing references are reported; recipes that need them are skipped. New or unsupported pipelines can still build during play.

For a future release, put a reviewed pack named `starter-pipelines.vrecipe` beside `VictoryLauncher.exe` and include it in the release ZIP and checksums. **Cut down on stutter** tries the bundled pack when there is no local catalog, then uses the normal warmer. Do not add captured files to Git or include game files, compiled caches, saves or logs in the release. The Night Drive comparison package does not contain a captured pack.

**Back up privately** is still available for exact local backup and restore. These ZIPs include `known-shaders.bin` with original game shader containers and must not be shipped or posted publicly.

Pipeline warming and its preview use the same profile, scope and installed runtime. With a recorded usage list, warm receipts are tied to the selected GPU’s saved library rather than the executable path. They can carry across compatible updates. A different driver, shader settings, missing library or previously unseen pipelines can still require work. The all-known scope also prepares the driver cache; its receipts remain path-specific.

Hardware DXR automatically enables Exact Wave64 reflections, geometry refits and the original reflection miss pass for preparation and Play. Geometry freeze and event tracing are diagnostics, not defaults. Interior shadow flicker can still occur.

Normal pipeline warming writes directly to the startup library in one multithreaded process and retries with isolated workers if it fails. **Prepare every known pipeline** still uses isolated workers.

Under **Settings → Memory & streaming**, sparse backing can use a folder you choose on a different drive. On the first game-folder selection the launcher tries to confirm local NVMe storage and a writable sparse-file folder on that volume, outside the installation. If it cannot, sparse backing stays off. Existing profiles and manual choices are respected. **Use launcher drive** restores the original folder location without changing the toggle.
