# Testing {#testing}

[TOC]

```powershell
dotnet test
```

## Automated tests

| Project | Covers |
|---|---|
| `CadBlockOptimizer.Domain.Tests` | Points, vectors and transforms; the base point arithmetic, checked against rotated, scaled, mirrored and 3D-rotated references; the eligibility rules. |
| `CadBlockOptimizer.Application.Tests` | `ChangeBasePointUseCase`, `FlattenBlockUseCase` and `ModifyBlockUseCase` against an in-memory drawing (`FakeDrawing`) that implements every port with a real geometry model. The tests assert that every displayed point stays where it was, that the picked point becomes the insertion point, the order of operations inside the undo group, the Flatten option (picked Z ignored, flattening after the move), and every rejection path. |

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
15. `CBO_BASEPOINT` with *Zero* on: snap to an endpoint with Z = 50. The
    reference does not move in Z and the block's base point stays at Z = 0.
16. `CBO_OPTIMIZE`, Block Contents: color ByBlock, layer 0, linetype ByBlock.
    Change a reference's color and linetype: the block follows it. Attributes
    of existing references take the same properties.
17. `CBO_OPTIMIZE`, Select Color...: pick an index color and a true color;
    both are applied exactly.
18. `CBO_OPTIMIZE`, Block References: type a new layer name. The layer is
    created and every reference in model space and paper space moves to it;
    references nested in other blocks keep their layer. Attributes that were
    on the reference's layer follow.
19. `CBO_OPTIMIZE` with an invalid layer name (for example `A<B`): the dialog
    warns and stays open.
20. `CBO_OPTIMIZE` on a dynamic block with a Base Point parameter: the base
    point option is disabled, the other options work.
21. `CBO_OPTIMIZE` with every option: one `UNDO` reverts all changes.
22. `CBO_OPTIMIZE` on a block nested in another block, with "Set nested
    references to layer 0 and ByBlock": the nested reference is on layer 0
    with ByBlock color, linetype and lineweight; changing the outer
    reference's properties changes the nested block too. The option is
    disabled for a block that is not nested anywhere.
23. `CBO_OPTIMIZE`, Lineweight ByBlock and 0.50 mm: with LWDISPLAY on, the
    contents show the expected weight.

24. `CBO_OPTIMIZE` on a block whose references are all scaled by 1000 (in
    model space and nested in another block, some rotated), with "Normalize
    reference scale to 1": nothing moves on screen, every reference shows
    scale 1 in Properties, attributes keep position and height. One `UNDO`
    restores the scale.
25. `CBO_OPTIMIZE` on a block with references scaled 1 and 2, or one mirrored
    reference: the option is disabled and the reason is shown.
26. `CBO_OPTIMIZE`, Block unit Meters in a millimeter drawing: the hint shows
    factor 1000; `INSERT` of the block afterwards comes in 1000 times larger.
    Existing references are unchanged.
27. `CBO_OPTIMIZE`, Scale uniformly on and Allow exploding off: the Block
    Definition dialog (`BLOCK`, pick the name) shows the same settings;
    `EXPLODE` refuses the references. For a dynamic block the settings also
    apply to the references displayed through anonymous blocks.

28. `CBO_OPTIMIZE`, Remove duplicate and overlapping objects, on a block with
    a line copied in place, a reversed copy, a line 0–10 and a line 5–15 on
    the same axis, two lines touching end to end, and a circle copied in
    place: the copies are deleted, 0–10 and 5–15 become one line 0–15, the
    touching lines stay. The command line reports the counts.
29. Same as 28 with the copy on another layer: it stays. With Block Contents
    Layer 0 also selected, it is removed.
30. Tolerance `0.01`: a line offset by 0.005 is combined; with `0.000001` it
    stays. An invalid tolerance (`abc`, `-1`) shows a warning and the dialog
    stays open. The option is disabled for a dynamic block.
