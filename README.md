# Victory Night Drive

A Windows launcher and tuned build of the VIctory / SandBar compatibility runtime. Night Drive brings setup, graphics preparation, game profiles, and play into one app. It runs a supported Xbox Series build from your own game files, with graphics translated to Direct3D 12.

**No game files are included.** You need your own legally obtained copy of the supported Xbox Series build. Night Drive is not affiliated with the game's developer or publisher, or with NVIDIA.

## Get started

1. Download the launcher ZIP from [Night Drive Releases](../../releases) and extract it into its own folder. Leave your game installation where it is.
2. Open `VictoryLauncher.exe`. Choose **Find my game…** and select the folder containing `game_scarlett_master.exe` (supported build: 1.0.2.1).
3. Choose **Cut down on stutter** to prepare shaders and known pipelines, or **Play without waiting** to get straight into the game. The first Play or preparation downloads and verifies the required Microsoft and NVIDIA components. If the x64 Visual C++ Redistributable is missing, Night Drive directs you to Microsoft.
4. Start with **Victory custom → Quality**. **SandBar defaults** is available for comparison; it uses SandBar's own settings on the same bundled executable. The profiles use separate graphics caches and share your saves.

## What's different in Night Drive

| Feature | What it does |
| --- | --- |
| **Guided setup and settings** | The home screen takes you from finding the game to playing. Graphics, memory, and compatibility controls have their own sections, with expert overrides available when needed. |
| **Quality and Balanced presets** | Quality defaults to Series X at 1440p, DLSS Quality (model L), and 95% texture share. Balanced changes only resolution (1080p to 1440p), DLSS mode, and texture share (90%). Both start with ray tracing and frame generation off. |
| **DirectStorage and sparse backing** | The presets use native DirectStorage without batching; batching is available separately. First-run setup can suggest sparse backing on a writable NVMe volume, and you can change or disable it in Memory & streaming. Neither option enables archive texture streaming. |
| **Texture and upload handling** | Reuses upload memory only after the GPU is done, trims idle upload pools, and retires and requeues streamed-out textures. This builds on SandBar's GPU memory model rather than replacing it. |
| **Graphics preparation** | Builds missing shaders and warms recorded pipelines against the active profile. **Smoother play** can warm the usual startup set or include everything Victory knows about. New or unsupported pipelines may still build during play. |
| **Shareable recipe packs** | **Smoother play → Advanced** can export pipeline recipes and shader references without exporting game shader bytes. Night Drive resolves those references from a matching local installation. No starter pack ships in the current preview. **Back up privately** is for local use only. |
| **Small download** | The preview ships the launcher, SandBar-based runtime, and native DirectStorage bridge, without vendor DLLs, saves, or graphics caches. Vendor components come from pinned, verified downloads. |

Refresh batching and longer remap history were adapted from [VIctory-Hydra Stage 18](https://github.com/ToLIManl/VIctory-Hydra/releases/tag/stage18). Thanks to ToLIManl and the Hydra contributors.

## Performance

There is no published Night Drive frame-rate benchmark for this preview. Some local runs showed worse gameplay performance than Quality Recovery despite matching logged settings; the cause is under investigation.

For a fair comparison, prepare each profile's cache, then play the same save and route. Compare frame rate, stutter, and how quickly textures appear after the initial graphics work settles. SandBar's own measurements are in its separate [memory notes](docs/memory.md#measured-results), not Night Drive benchmark results.

## Requirements and troubleshooting

- **Windows x64**, an AVX2-capable CPU, a recent graphics driver, an SSD, and **32 GB of RAM or more** recommended. Use a fast NVMe drive with free space if using sparse backing.
- The recommended NVIDIA path uses a GeForce RTX GPU. For SandBar's ReBAR GPU memory pools, use **Windows 11 24H2 or newer**, an RTX 30-series or newer card with **Resizable BAR enabled**, and a current driver. Check `winver` and NVIDIA Control Panel → Help → System Information. The GPU memory pools are unavailable when the platform cannot expose the required GPU upload heaps; see [SandBar's memory notes](docs/memory.md).
- On a lower-memory GPU, try **Series S**. Texture pop-in and first-visit stutter can still occur under memory pressure or when a scene uses graphics not yet prepared.
- **F1** opens in-game settings; **F3** shows performance stats. Use **Activity → Open session logs** to find the log for your last action. When reporting an issue, include the build, profile, GPU, Windows version, and relevant log lines. Remove private paths and other personal details before sharing.

## Build and learn more

- [Build the runtime, bridge, and matching release ZIPs](docs/release-packaging.md#build-and-verify)
- [Night Drive launcher guide](tools/launcher/README.md)
- [Runtime settings](docs/settings.md), [DLSS and frame generation](docs/dlss.md), and [troubleshooting](docs/troubleshooting.md)
- [Architecture](docs/architecture.md), [memory model](docs/memory.md), and [asset policy](docs/asset-policy.md)

## Credits

Night Drive builds on [VIctory-SandBar](https://github.com/SandBar-developer/VIctory-SandBar) (baseline `9d08a24f`), which continues VIctory and VIctory-NVIDIA. See [source lineage](docs/release-packaging.md#source-lineage). The credits below also acknowledge work inherited through SandBar.

- **trustno1-coder**, who maintains the
  [NVIDIA fork](https://codeberg.org/TrustNo1-Coder/VIctory-NVIDIA) this project continues,
  and everyone who sent it pull requests: everything above the memory model.
- **[foxhound](https://github.com/readmet3xt-lab/foxhound)** by
  readmet3xt-lab: the base of that work since 2026-11-26, and through it:
- **[VIctory](https://github.com/Marvisak/VIctory)** by Marvisak and its
  contributors: the loader, the runtime services, the Direct3D 12 back end and
  the shader recompiler.
- **[fxceless/victory-fork](https://github.com/fxceless/victory-fork)**,
  **[avatarmanz/VIctory-7900XTX](https://github.com/avatarmanz/VIctory-7900XTX)**,
  **[codec-d/cool_fox](https://github.com/codec-d/cool_fox)**,
  **[DexNom/VIctory](https://github.com/DexNom/VIctory)**,
  Leonida, Kelvaroq's fork, Neptune, xcl, and the others foxhound's README
  names.
- **[Belobug/VIctory-Belobug-AMD](https://github.com/Belobug/VIctory-Belobug-AMD)**:
  ported here by hand, among them the descriptor-heap record switches
  (`VICTORY_SYNC_FINE`, `VICTORY_SPANS_QUICK`, `VICTORY_HEAP_SYNC_AT_SUBMIT`),
  the frame-rate switch and the texture-queue work; the upstream history records the
  Belobug commits they came from.
- **[lobomfz/VIctory-xmem](https://github.com/lobomfz/VIctory-xmem)**: sharing
  the title's memory between CPU and GPU by residency instead of by copies,
  done there with a driver patch on Linux/RADV, was the inspiration for this
  fork's memory model. No code of it is used here.
- Testing save sharing (F1 > EXPORT SAVE / IMPORT SAVE) with their own saves:
  [DueTonight](https://github.com/DueTonight) and
  [mikan123pro](https://github.com/mikan123pro).
- NVIDIA Streamline, DLSS and Reflex are NVIDIA's; they are loaded at run time
  from verified vendor downloads or a supplied SDK folder.
- Much of this fork's code was written with
  [Claude Code](https://claude.com/claude-code).

What it carries from earlier forks, in detail:
[docs/findings.md](docs/findings.md#what-victory-sandbar-carries-from-earlier-victory-forks).

## License

GPL-3.0-or-later, as VIctory and foxhound. See
[LICENSE](LICENSE); the one file that is not covered is named in
[docs/asset-policy.md](docs/asset-policy.md). NVIDIA's, AMD's and Microsoft's
files are downloaded at run time from their own sources, under their own
licences, and are not part of this repository or its releases.
