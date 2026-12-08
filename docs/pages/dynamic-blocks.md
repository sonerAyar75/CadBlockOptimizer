# Dynamic blocks {#dynamic_blocks}

[TOC]

## What is different

A dynamic block keeps, besides its geometry, an **evaluation graph** of
parameters (linear, flip, visibility, alignment...), their grips and the
actions that react to them (stretch, move, scale, flip...). The graph lives
in the definition's extension dictionary under `ACAD_ENHANCEDBLOCK`.

References whose dynamic properties were changed display an **anonymous
representation** (`*U...`), a copy of the definition evaluated with that
reference's property values. All of them must be updated together.

## Findings that shaped the design

The approach was chosen after experiments with AutoCAD 2026 (`accoreconsole`)
on the sample dynamic blocks shipped with AutoCAD (*Architectural - Metric*):
for each block, two references were inserted with rotation and scale, one
was modified through a dynamic property, the base point was changed, and a
further property change was compared with a control drawing.

| Method | Display right after the change | After a later grip/property edit |
|---|---|---|
| Change `Origin` only | unchanged | **wrong** for every tested block |
| Shift geometry with `TransformBy` | unchanged | correct only for constraint-based blocks; **wrong** for stretch/flip parameters |
| Rewrite graph points through a `DwgFiler` round trip | — | **AutoCAD crashed** (access violation) |

The parameters, grips and actions are `ImpDBObject` instances with no
managed wrapper. They are not entities, so `TransformBy` cannot reach them,
and writing their data back is unsafe.

## Chosen approach: the Block Editor

The Block Editor presents parameters, grips and actions as ordinary
selectable objects, and moving them there is a supported, user-level
operation. CadBlockOptimizer.Infrastructure.AutoCad.Blocks.DynamicBlockContentShifter therefore runs:

1. `-BEDIT <name>`
2. `BVMODE = 1` so objects hidden by the current visibility state are selectable too
3. `UCS World`
4. `MOVE ALL` by the shift vector
5. `BSAVE`, which regenerates the anonymous representations
6. `BCLOSE`

Layers used by the block are temporarily unlocked and thawed
(CadBlockOptimizer.Infrastructure.AutoCad.Editing.LayerAccessScope), because `ALL` skips objects on such
layers. The references, including those that display anonymous
representations, are then moved as for static blocks.

## Base Point parameter: not supported yet

A dynamic block may contain a **Base Point parameter**. When present, it, not
the definition origin, defines where the block attaches. Moving it along with
everything else would leave the attachment point unchanged, so the command
**rejects** such blocks and explains why. Its presence is detected read-only
by CadBlockOptimizer.Infrastructure.AutoCad.DynamicBlocks.EvaluationGraphInspector, which lists the graph's objects
with CadBlockOptimizer.Infrastructure.AutoCad.DynamicBlocks.OwnershipCollectingFiler.

To change the insertion point of such a block, open it with `BEDIT` and move
the Base Point parameter itself.

## Limits

- The Block Editor cannot already be open, and `BLOCKEDITLOCK` must be 0.
- Geometric *Fix* constraints can resist the move (see @ref usage).
- This path drives AutoCAD commands, so it needs the full AutoCAD, not the
  core console.
