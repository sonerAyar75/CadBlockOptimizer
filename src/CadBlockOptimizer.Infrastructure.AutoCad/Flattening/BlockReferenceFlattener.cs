using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>Moves a nested block reference so its insertion point lies on the target plane.</summary>
/// <remarks>
/// Only references whose own XY plane is horizontal are moved; a rotated-in-3D
/// reference is skipped. The contents of the nested definition are not
/// changed: flatten that block separately if needed.
/// </remarks>
public sealed class BlockReferenceFlattener : IEntityFlattener
{
    /// <inheritdoc />
    public bool CanFlatten(Entity entity) => entity is BlockReference;

    /// <inheritdoc />
    public FlattenOutcome Flatten(Entity entity, double elevation)
    {
        var reference = (BlockReference)entity;

        if (!Elevation.IsHorizontal(reference.BlockTransform.CoordinateSystem3d.Zaxis))
        {
            return FlattenOutcome.Skipped;
        }

        // TransformBy also moves the attribute references of the nested block.
        return Elevation.MoveTo(reference, reference.Position.Z, elevation);
    }
}
