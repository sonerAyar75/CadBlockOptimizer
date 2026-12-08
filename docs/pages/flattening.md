# Flattening block contents {#flattening}

[TOC]

Blocks often contain objects with stray Z values: lines with one end at
Z = 0.0001, polylines at some elevation, splines with 3D points. Flattening
moves every object of a block definition onto one horizontal plane.

## Two ways to flatten

| Where | What happens |
|---|---|
| `CBO_FLATTEN` | The contents are flattened onto the plane of the current base point. The base point and the references do not move. |
| `CBO_BASEPOINT` option **Flatten**, or **Flatten objects** in `CBO_OPTIMIZE` together with a new base point | The base point is moved as usual, then the contents are flattened onto the plane of the base point. The Z of the specified point is ignored: with **Override base point Z to 0** the base point goes to block Z = 0, otherwise it keeps its current Z. If the specified point equals the base point in X and Y, only flattening takes place. |
| `CBO_OPTIMIZE`, **Flatten objects** without a new base point | Same as `CBO_FLATTEN`. |

At the `CBO_BASEPOINT` point prompt, type `F` to switch the option on or off;
the current state is shown above the prompt. The setting is remembered until
AutoCAD is closed.

The target plane is Z = Z of the base point, in block coordinates. For most
blocks this is Z = 0.

## What is flattened

Each entity is handled by the first matching
CadBlockOptimizer.Infrastructure.AutoCad.Flattening.IEntityFlattener:

| Entity | How | Flattener |
|---|---|---|
| Line | Z of both end points. | CadBlockOptimizer.Infrastructure.AutoCad.Flattening.LineFlattener |
| 3D polyline | Z of every vertex. | CadBlockOptimizer.Infrastructure.AutoCad.Flattening.Polyline3dFlattener |
| Spline | Z of every fit point, then of every control point still off the plane. | CadBlockOptimizer.Infrastructure.AutoCad.Flattening.SplineFlattener |
| 3D face | Z of the four corners. | CadBlockOptimizer.Infrastructure.AutoCad.Flattening.FaceFlattener |
| Nested block reference | Insertion point moved along Z (with its attributes). | CadBlockOptimizer.Infrastructure.AutoCad.Flattening.BlockReferenceFlattener |
| Arc, circle, ellipse, polyline, 2D polyline | The whole curve moved along Z (center / elevation). | CadBlockOptimizer.Infrastructure.AutoCad.Flattening.PlanarCurveFlattener |
| Anything else with flat extents: text, attribute definitions, hatches, dimensions, points, 2D solids | The whole entity moved along Z. | CadBlockOptimizer.Infrastructure.AutoCad.Flattening.ExtentsFlattener |

Attribute references of every existing reference are moved onto the same
plane too, since they are copies a definition change does not update.

## What is skipped

An object is left alone, and counted as *skipped*, when flattening would
change its shape:

- curves, text and other planar objects on a **tilted plane** (a tilted circle
  would turn into an ellipse);
- nested block references rotated in 3D;
- truly 3D objects: solids, surfaces, meshes, regions on a tilted plane;
- objects without extents (rays, construction lines, empty text).

The command line reports how many objects were flattened, were already flat,
and were skipped. Flatten skipped objects manually if needed, for example with
`FLATTEN` from Express Tools after exploding.

## Notes

- Spline control points are set only when flattening the fit points was not
  enough (for example because of 3D end tangents). Like the same edit in
  AutoCAD, this discards the spline's fit data.
- Nested block *definitions* are not flattened recursively; run
  `CBO_FLATTEN` on the nested block as well.
- For dynamic blocks the definition is changed directly and the anonymous
  representations are regenerated. Parameters and grips keep their Z.
- Flattening is part of the same undo group: one `UNDO` reverts it.
