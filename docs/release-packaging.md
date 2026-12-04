# Night Drive release packaging

## Source lineage

This is a fresh Git snapshot of the cumulative Night Drive development tree
(`6e1804009be1b0def78bf1394c3f3b6f68efbd8e`), based on SandBar `9d08a24f`
and incorporating local launcher and runtime changes. SandBar continues the
VIctory / VIctory-NVIDIA work. Keep upstream source notices and the GPL licence.
A fresh history is not a change of ownership or clearance to publish.

## What goes in the launcher ZIP

- `VictoryLauncher.exe` and its original icon, default settings, bindings,
  documentation, and checksums.
- One bundled `runtime/victory.exe`, based on SandBar, plus the Night Drive
  DirectStorage bridge. The SandBar defaults profile uses that same executable;
  it is not a second stock executable.
- No vendor DLLs. Play and graphics preparation fetch pinned x64 Agility,
  DXC/DXIL, DirectStorage and NVIDIA Streamline packages directly from the
  vendors. See `tools/launcher/VendorSetup.cs` for URLs, versions and hashes.
  Notices are extracted with the selected files. Visual C++ comes from the
  system x64 redistributable; setup links to Microsoft if it is missing or old.
- Publish the companion source archive alongside the binary ZIP. `SOURCE.txt`
  in the launcher ZIP names the exact snapshot and source archive checksum.

Never package the game executable, title DLLs or archives, game assets, shader
containers, translated shaders, driver pipeline caches, private recipe backups,
profiles, saves, screenshots or logs. Use an explicit package manifest and check
its contents, including any nested archive, before release. The launcher reads
inputs from the player's own installation and prepares graphics files locally.
The current ZIP has no starter recipe pack. A future `.vrecipe` pack should be
reviewed separately: it contains pipeline metadata and references, not shader
code. Leave it out unless approved for that release.

This checklist is not legal clearance. Review the inherited source and the
scope of the prior takedown, the provenance of policy exceptions (including the
BCPack format tables), and the exact licences of bundled vendor files before
making the source or the launcher public.

## Build and verify

Use x64 Visual Studio Build Tools with the C++ workload, Windows SDK, the
Rust toolchain pinned in `rust-toolchain.toml`, PowerShell 7, and Python 3.11+
for packaging. From the repository root in an x64 developer shell:

```powershell
pwsh -File tools/launcher/BuildRuntime.ps1 -TargetDirectory <external-target-folder>
```

The original pinned runtime was built from the runtime source at `72b8177d`
in the cumulative development lineage, with the 14.52 x64 MSVC toolset.
It was built with `VICTORY_DXIL` pointing to the Windows SDK 10.0.26100.0
x64 `dxil.dll`. For new releases, use the script above: it remaps compiler
paths under the checkout, Cargo home and target directory. The runtime's
output policy uses the destination's `.victory-root` marker ancestry rather
than embedding the build checkout. Identical source does not promise
bit-identical builds across toolsets and environments. Use the actual release
binary hashes; the script's executable is under `x86_64-pc-windows-msvc/release`
in the target directory.
Build the bridge using the official DirectStorage SDK 1.4.0 and the x64 command
in `tools/native-dstorage-bridge/README.md` (release bridge: `/O2`, no test macros).
Place `victory.exe` and `victory-dstorage-bridge.dll` in a staging folder outside Git.
Update the runtime pin in `Engine.cs`. `RuntimeStore.cs` references that pin;
update its other hashes only if those payload files change.

```text
python tools/launcher/package_release.py --binaries <staging-folder> --output <new-release.zip> --build-root <external-build-root>
```

The packager requires a clean commit, validates both binary pins and the payload
allowlist, and generates a corresponding source ZIP from tracked files only.
It rejects build-machine paths in both archives. Pass each additional build
root using `--build-root`, especially when packaging binaries built elsewhere.
For a local install check, extract the binary ZIP; `VictoryLauncher.exe --setup-runtime <scratch-home>`
installs and checks dependencies in an isolated location without running a game.
The runtime install path changes relative to the earlier bundled launcher; native
pipeline warm receipts may need refreshing even when translated shaders remain valid.
