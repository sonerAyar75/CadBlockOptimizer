# CadBlockOptimizer

An AutoCAD 2025+ plug-in that moves a block's **base point** (insertion point)
to any point you pick. Every existing reference of that block keeps its
position, rotation and scale in the drawing, and so do its attributes.

| | |
|---|---|
| Commands | `CBO_BASEPOINT`, `CBO_FLATTEN` |
| AutoCAD | 2025 and later (.NET 8) |
| Blocks | static and dynamic blocks, in every layout and nested in other blocks |

## Quick start

1. Build the solution: `dotnet build -c Release`
2. In AutoCAD, run `NETLOAD` and choose
   `src/CadBlockOptimizer.Plugin.AutoCad/bin/Release/net8.0-windows/CadBlockOptimizer.Plugin.AutoCad.dll`.
3. Type `CBO_BASEPOINT`, select a block reference, then pick the new base point.
   Type `F` at the point prompt to also flatten the block contents (Z values).

`CBO_FLATTEN` flattens a block's contents onto its base point plane without
moving the base point. A single `UNDO` reverts either command.

## Documentation

- [Usage and troubleshooting](docs/pages/usage.md)
- [Architecture](docs/pages/architecture.md)
- [How the base point change works](docs/pages/base-point-math.md)
- [Dynamic blocks](docs/pages/dynamic-blocks.md)
- [Flattening block contents](docs/pages/flattening.md)
- [Extending the plug-in](docs/pages/extending.md)
- [Testing](docs/pages/testing.md)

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
  CadBlockOptimizer.Plugin.AutoCad          commands and composition root (NETLOAD this)
tests/
  CadBlockOptimizer.Domain.Tests
  CadBlockOptimizer.Application.Tests
docs/
  Doxyfile, build-docs.ps1, pages/
```
