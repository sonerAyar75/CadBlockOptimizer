# Testing {#testing}

[TOC]

```powershell
dotnet test
```

## Automated tests

| Project | Covers |
|---|---|
| `CadBlockOptimizer.Domain.Tests` | Points, vectors and transforms; the base point arithmetic, checked against rotated, scaled, mirrored and 3D-rotated references; the eligibility rules. |
| `CadBlockOptimizer.Application.Tests` | `ChangeBasePointUseCase` and `FlattenBlockUseCase` against an in-memory drawing (`FakeDrawing`) that implements every port with a real geometry model. The tests assert that every displayed point stays where it was, that the picked point becomes the insertion point, the order of operations inside the undo group, the Flatten option (picked Z ignored, flattening after the move), and every rejection path. |

The AutoCAD adapters are thin and are verified manually inside AutoCAD.

## Manual test checklist (AutoCAD)

Use a copy of a drawing. For each case, run `CBO_BASEPOINT`, then check that
nothing moved, that the grip of each reference now sits on the picked point,
and that one `UNDO` restores the original state.

1. Static block with references at different rotations, scales and a mirrored one.
2. Static block with attributes: attribute text must not move.
3. Static block nested in another block, and inserted in a paper space layout.
4. Static block with entities on a locked layer.
5. Dynamic block with stretch and flip parameters (for example *Door - Metric*
   from AutoCAD's `Sample/en-us/Dynamic Blocks` drawings, if it has no Base
   Point parameter), with one reference modified through its grips. After the
   change, edit a grip again: the geometry must react from the right place.
6. Dynamic block with visibility states: objects in hidden states must move too.
7. Constraint-based dynamic block (for example *Door Elevation - Metric*).
8. Dynamic block with a Base Point parameter: must be rejected with an explanation.
9. Xref and anonymous blocks: must be rejected.
10. Pick a point in a rotated UCS.
11. Static block with a line whose end points have different Z, a circle and an
    arc at Z = 5, a polyline with an elevation, and a 3D spline: run
    `CBO_FLATTEN`; all must lie at the base point Z (check with `LIST`).
12. A circle on a tilted plane and a 3D solid in the block: reported as skipped,
    left unchanged.
13. `CBO_BASEPOINT` with *Flatten* on, picking a point with a different Z:
    the base point keeps its Z, the contents are flat, one `UNDO` reverts both.
14. Flatten a block with attributes at a different Z: attribute text moves
    onto the plane in every reference.
