# CadBlockOptimizer

> **This repository is archived.** CadBlockOptimizer is now part of TTTools, a package of AutoCAD tools, where it is called BlockTool. Development continues there; this version is no longer maintained.

An AutoCAD 2025+ plug-in for cleaning up block definitions in one step,
without moving anything in the drawing.

| | |
|---|---|
| Commands | `CBO_OPTIMIZE` (dialog), `CBO_BASEPOINT`, `CBO_FLATTEN` |
| AutoCAD | 2025 and later (.NET 8, 64-bit) |
| Blocks | static and dynamic blocks, in every layout and nested in other blocks |
| License | [MIT](LICENSE) |

## Features

- **Base point.** Moves a block's base point to any point you specify; every
  reference keeps its position and attributes stay where they are. The Z of
  the new base point can be forced to 0 for 2D drawings.
- **Flatten.** Puts lines, arcs, circles, polylines, splines and other objects
  of the block onto the base point elevation.
- **Content properties.** Sets color, layer, linetype and lineweight of every
  object in the block, for example the common standard of layer 0 with
  ByBlock properties.
- **References.** Moves the references in model space and layouts to a layer,
  and sets nested references to layer 0 and ByBlock.
- **Units and scale.** Sets the block unit, uniform scaling and the explodable
  flag, and moves a common reference scale (for example 1000 after a
  meter/millimeter mix-up) into the block definition.
- **Duplicates and overlaps.** Deletes duplicate objects and combines
  overlapping collinear lines inside the block.

All changes are chosen in one dialog and applied as a single undo step.

## Quick start

1. Build the solution (.NET SDK 9.0.200 or later; the plug-in targets .NET 8):

   ```powershell
   dotnet build -c Release
   ```

2. In AutoCAD, run `NETLOAD` and choose
   `src/CadBlockOptimizer.Plugin.AutoCad/bin/Release/net8.0-windows/CadBlockOptimizer.Plugin.AutoCad.dll`.
3. Type `CBO_OPTIMIZE`, select a block reference, choose the changes in the
   **Optimize Block** dialog and click OK.

A single `UNDO` reverts each command. Try the plug-in on a copy of a drawing
first.

## Documentation

- [Usage and troubleshooting](docs/pages/usage.md)
- [Architecture](docs/pages/architecture.md)
- [How the base point change works](docs/pages/base-point-math.md)
- [Dynamic blocks](docs/pages/dynamic-blocks.md)
- [Flattening block contents](docs/pages/flattening.md)
- [Extending the plug-in](docs/pages/extending.md)
- [Testing](docs/pages/testing.md)
- [Changelog](CHANGELOG.md)

Generate the HTML documentation (Doxygen and Graphviz required):

```powershell
./docs/build-docs.ps1 -Open
```

## Repository layout

```
src/
  CadBlockOptimizer.Domain                  geometry and block rules, no dependencies
  CadBlockOptimizer.Application             use cases and ports (interfaces)
  CadBlockOptimizer.Infrastructure.AutoCad  AutoCAD implementations of the ports
  CadBlockOptimizer.Plugin.AutoCad          commands, dialog and composition root (NETLOAD this)
tests/
  CadBlockOptimizer.Domain.Tests
  CadBlockOptimizer.Application.Tests
docs/
  build-docs.ps1, pages/
Doxyfile                                    documentation settings (run doxygen here)
```

## Contributing

Issues and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md)
for building, testing and coding conventions.

## License

Released under the [MIT License](LICENSE). Copyright (c) 2026 Soner Ayar.

AutoCAD is a registered trademark of Autodesk, Inc. This project is not
affiliated with or endorsed by Autodesk.
