# CadBlockOptimizer

An AutoCAD 2025+ plug-in for cleaning up block definitions. It moves a
block's **base point** to any point you specify while every reference keeps
its position, flattens the block contents onto one plane, sets the color,
layer, linetype and lineweight of the contents, moves all references to a
layer, sets the block units and moves a common reference scale into the
definition.

| | |
|---|---|
| Commands | `CBO_OPTIMIZE` (dialog), `CBO_BASEPOINT`, `CBO_FLATTEN` |
| AutoCAD | 2025 and later (.NET 8) |
| Blocks | static and dynamic blocks, in every layout and nested in other blocks |

## Quick start

1. Build the solution: `dotnet build -c Release`
2. In AutoCAD, run `NETLOAD` and choose
   `src/CadBlockOptimizer.Plugin.AutoCad/bin/Release/net8.0-windows/CadBlockOptimizer.Plugin.AutoCad.dll`.
3. Type `CBO_OPTIMIZE`, select a block reference, choose the changes in the
   **Optimize Block** dialog and click OK.

A single `UNDO` reverts each command.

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
  build-docs.ps1, pages/
Doxyfile                                    documentation settings (run doxygen here)
```
