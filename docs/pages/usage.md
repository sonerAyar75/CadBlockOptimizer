# Usage and troubleshooting {#usage}

[TOC]

## Requirements

- AutoCAD 2025 or later (the plug-in targets .NET 8, x64).
- .NET 8 SDK to build.

## Build

```powershell
dotnet build -c Release
dotnet test
```

The AutoCAD assemblies come from the `AutoCAD.NET` NuGet package as
compile-time references only; AutoCAD supplies them at runtime, so they are
not copied to the output folder.

## Load into AutoCAD

1. Run `NETLOAD`.
2. Select `src/CadBlockOptimizer.Plugin.AutoCad/bin/Release/net8.0-windows/CadBlockOptimizer.Plugin.AutoCad.dll`.
3. The command line shows `CadBlockOptimizer loaded. Commands: CBO_BASEPOINT, CBO_FLATTEN`.

If AutoCAD refuses the file, either add the output folder to the trusted
locations (`TRUSTEDPATHS`, Options → Files → Trusted Locations) or answer
*Load* in the security prompt. Keep `SECURELOAD` enabled.

## Run `CBO_BASEPOINT`

1. **Select a block reference.** Any insert of the block will do.
2. **Pick the new base point.** Object snaps work as usual; a rubber band is
   drawn from the current insertion point. Coordinates are read in the current UCS.
   Type `F` (*Flatten*) at this prompt to also flatten the block contents; see @ref flattening.

The block definition is changed so that the picked point becomes its base
point. Every reference of the block, in every layout and nested in other
blocks, keeps its appearance; only its insertion point moves onto the new
base point. Attribute references stay where they are.

The whole operation is one undo group: a single `UNDO` reverts it.

## Run `CBO_FLATTEN`

Select a block reference. The contents of its definition are moved onto the
plane of the base point; the base point and the references stay where they
are. See @ref flattening for what is flattened and what is skipped.

## Messages

| Message | Meaning |
|---|---|
| `base point changed, N reference(s) kept in place` | Success. |
| `the picked point already is the base point` | Nothing to do. |
| `Flattened N object(s), M already flat.` | Flattening result; skipped objects are listed separately. See @ref flattening. |
| `base point unchanged. Flattened ...` | Flatten was on and the picked point equals the base point in X and Y. |
| `layouts cannot be processed` | A layout block was selected. |
| `external references (xrefs) cannot be processed` | Change the block in the xref's source drawing. |
| `anonymous blocks cannot be processed` | Dimensions, tables, hatch patterns and similar internal blocks. |
| `the dynamic block has a Base Point parameter` | See @ref dynamic_blocks. |
| `the picked reference has a zero scale` | The reference is degenerate; fix its scale first. |
| `Base point change failed: ...` | An AutoCAD operation failed. Run `UNDO` if the drawing was partly changed. |

## Troubleshooting

- **Dynamic block: "Close the Block Editor first".** The command uses the
  Block Editor internally, so it cannot run while the editor is open.
- **Dynamic block: "Block editing is locked".** Set `BLOCKEDITLOCK` to 0.
- **Dynamic block with geometric constraints that use *Fix*.** A fixed
  constraint pins geometry to an absolute position and can stop the internal
  `MOVE`. Remove the Fix constraint, change the base point, and add it back.
