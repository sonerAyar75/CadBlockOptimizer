# Usage and troubleshooting {#usage}

[TOC]

## Requirements

- AutoCAD 2025 or later (the plug-in targets .NET 8, x64).
- .NET SDK 9.0.200 or later to build (the solution uses the `.slnx` format).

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
3. The command line shows `CadBlockOptimizer loaded. Commands: CBO_OPTIMIZE, CBO_BASEPOINT, CBO_FLATTEN`.

If AutoCAD refuses the file, either add the output folder to the trusted
locations (`TRUSTEDPATHS`, Options → Files → Trusted Locations) or answer
*Load* in the security prompt. Keep `SECURELOAD` enabled.

A loaded .NET assembly cannot be unloaded: restart AutoCAD before loading a
new build.

## Commands

| Command | Purpose |
|---|---|
| `CBO_OPTIMIZE` | Opens the **Optimize Block** dialog: base point, flattening, content properties and reference layer in one step. |
| `CBO_BASEPOINT` | Changes the base point from the command line. |
| `CBO_FLATTEN` | Flattens the block contents from the command line. |

Every command is one undo group: a single `UNDO` reverts it.

## Optimize Block dialog (`CBO_OPTIMIZE`)

1. **Select block reference.** Any reference of the block will do.
2. **Choose the changes** in the dialog and click **OK**.
3. **Specify new base point**, if that option is selected. Object snaps work
   as usual; a rubber band is drawn from the current insertion point.

| Section | Option | Effect |
|---|---|---|
| Base Point | Specify new base point | The specified point becomes the block's base point. Every reference keeps its position; only its insertion point moves. |
| Base Point | Override base point Z to 0 | Ignores the Z coordinate of the specified point. The base point is placed on the XY plane of the block, so an object snap on geometry with a stray Z value does not lift the block. On by default. |
| Block Contents | Flatten objects to base point elevation | See @ref flattening. |
| Block Contents | Color | Sets the color of every object in the block: ByLayer, ByBlock, a standard color, or any color from **Select Color...** (index or true color). |
| Block Contents | Layer | Puts every object in the block on this layer. Layer `0` lets the objects take the layer of each reference. |
| Block Contents | Linetype | Sets the linetype of every object: ByLayer, ByBlock or any loaded linetype. Load other linetypes with `LINETYPE` first. |
| Block Contents | Lineweight | Sets the lineweight of every object: ByLayer, ByBlock, Default or a standard lineweight. |
| Block Contents | Remove duplicate and overlapping objects | Deletes copies of lines, arcs, circles, ellipses, lightweight polylines, points and nested blocks, and combines lines that overlap on the same line into one line. Lines that only touch end to end are kept. Only objects with the same layer, color, linetype, linetype scale, lineweight, transparency and thickness are combined; runs after the property options, so those can make them match. **Tolerance** is the largest distance at which points count as equal, in block units (default 0.000001). Not available for dynamic blocks, whose actions refer to individual objects. Text, hatches, dimensions and attribute definitions are not touched. |
| Units and Scale | Block unit | The unit AutoCAD uses to scale the block when it is inserted into a drawing with other units. The line below shows the drawing units and the resulting factor. Existing references are not rescaled. |
| Units and Scale | Scale uniformly | References can only be scaled by the same factor along X, Y and Z. |
| Units and Scale | Allow exploding | Whether references of the block can be exploded. |
| Units and Scale | Normalize reference scale to 1 | When every reference has the same uniform scale (for example 1000 after a meter/millimeter mix-up), scales the block contents by that factor about the base point and sets every reference to scale 1. The drawing looks the same. Not available for dynamic blocks, mirrored references, or references with different or non-uniform scales; the line below the option says why. |
| Block References | Layer | Moves the references in model space and layouts to this layer. References nested in other blocks are not moved; see the next option. Attributes on the reference's layer move with it. |
| Block References | Set nested references to layer 0 and ByBlock | Puts every reference nested in another block on layer `0` with color, linetype and lineweight `ByBlock`, so it takes the properties of the outer block's reference. On by default; available only when the block is nested somewhere. |

Typed layer names that do not exist are created. Content properties are also
applied to the attributes of all existing references. The dialog remembers
its choices until AutoCAD is closed.

A common setup for reusable blocks: contents on layer `0` with color,
linetype and lineweight `ByBlock`, references on the layer they belong to, and
nested references on layer `0` with `ByBlock` properties so the whole chain
follows the outermost reference. Some standards keep nested references on
their own layers to control their visibility separately; clear the nested
option in that case.

If the block is a dynamic block with a Base Point parameter, the base point
option is disabled; the other options remain available.

The unit and scale settings show the block's current values; they are only
written when you change them, and are not remembered between runs. After a
reference scale normalization, dimensions inside the block measure the new
size, and text inside the block keeps its displayed size. Set the block unit
to match the new size if the scale came from a unit mismatch.

## CBO_BASEPOINT

1. **Select block reference.**
2. **Specify new base point.** The prompt shows the current settings and
   offers two options:

```
Current settings: Flatten = Off, Override base point Z to 0 = On
Specify new base point or [Flatten/Zero]:
```

Type `F` to toggle flattening, `Z` to toggle the Z override. Both settings
are remembered until AutoCAD is closed.

## CBO_FLATTEN

Select a block reference. The contents of its definition are moved onto the
plane of the base point; the base point and the references stay where they
are. See @ref flattening for what is flattened and what is skipped.

## Messages

| Message | Meaning |
|---|---|
| `base point changed; N references updated.` | Success. |
| `the specified point is already the base point. No changes made.` | Nothing to do. |
| `N objects flattened, M already flat.` | Flattening result; skipped objects are listed separately. See @ref flattening. |
| `base point unchanged. ...` | Flatten was on and the specified point equals the base point in X and Y. |
| `properties of N objects updated.` | Content color, layer or linetype applied. |
| `N references moved to layer "X".` | Reference layer applied. |
| `layout blocks are not supported.` | A layout block was selected. |
| `external references are not supported.` | Change the block in the xref's source drawing. |
| `anonymous blocks are not supported.` | Dimensions, tables, hatch patterns and similar internal blocks. |
| `the dynamic block contains a Base Point parameter` | See @ref dynamic_blocks. |
| `the selected reference has a scale factor of zero.` | The reference is degenerate; fix its scale first. |
| `Operation failed: ...` | An AutoCAD operation failed. Run `UNDO` if the drawing was partially modified. |

## Troubleshooting

- **Dynamic block: "Close the Block Editor first".** The command uses the
  Block Editor internally, so it cannot run while the editor is open.
- **Dynamic block: "Block editing is locked".** Set `BLOCKEDITLOCK` to 0.
- **Dynamic block with geometric constraints that use *Fix*.** A fixed
  constraint pins geometry to an absolute position and can stop the internal
  `MOVE`. Remove the Fix constraint, change the base point, and add it back.
- **"Linetype ... is not loaded".** Load the linetype with `LINETYPE`, then
  run the command again.
