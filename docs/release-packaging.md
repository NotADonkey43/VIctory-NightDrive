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
- Approved redistributable dependencies needed by that runtime, with the required
  notices: Direct3D 12 Agility, DXC/DXIL, DirectStorage, Visual C++ runtime, and
  NVIDIA Streamline, DLSS and frame generation. Review the exact versions and
  terms before distributing; vendor provenance alone does not grant permission.
- Corresponding source (or another GPL-compliant means of providing it) for the
  exact bundled runtime and applicable components. The launcher-only source in
  the current local ZIP is not the complete runtime source.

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
