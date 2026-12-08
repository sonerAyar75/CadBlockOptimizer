using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using BlockBasePointCalculator = CadBlockOptimizer.Core.Blocks.BlockBasePointCalculator;

namespace CadBlockOptimizer.Application;

internal sealed record BasePointChangeResult(
    int EntityCount,
    int ReferenceCount);

/// <summary>
/// Moves the insertion (base) point of a block definition while keeping
/// every existing reference visually in place.
/// </summary>
internal static class BlockBasePointService
{
    /// <summary>
    /// Returns a reason why the definition cannot be processed, or null.
    /// </summary>
    public static string? GetUnsupportedReason(BlockTableRecord definition)
    {
        if (definition.IsLayout)
            return "Layout blokları desteklenmez.";

        if (definition.IsFromExternalReference || definition.IsDependent)
            return "Xref (dış referans) blokları desteklenmez.";

        if (definition.IsAnonymous)
            return "Anonim bloklar (dinamik blok kopyaları, ölçü vb.) desteklenmez.";

        if (definition.IsDynamicBlock)
            return "Dinamik bloklar henüz desteklenmez (parametreler kaydırılamaz).";

        return null;
    }

    /// <param name="newBasePointLocal">
    /// The new base point, in the block definition's own coordinates.
    /// </param>
    public static BasePointChangeResult ChangeBasePoint(
        Transaction transaction,
        BlockTableRecord definition,
        Point3d newBasePointLocal)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(definition);

        var origin = AcadGeometryConverter.ToCore(definition.Origin);
        var newBase = AcadGeometryConverter.ToCore(newBasePointLocal);

        // 1) Compute every reference's new position BEFORE touching the
        //    definition, while BlockTransform still reflects the old state.
        var referenceUpdates = new List<(ObjectId Id, Vector3d Offset)>();

        foreach (ObjectId referenceId in definition.GetBlockReferenceIds(
                     directOnly: true,
                     forceValidity: false))
        {
            var reference = (BlockReference)transaction.GetObject(
                referenceId, OpenMode.ForRead);

            var offset = BlockBasePointCalculator.CalculatePositionOffset(
                origin,
                newBase,
                AcadGeometryConverter.ToCore(reference.BlockTransform));

            referenceUpdates.Add(
                (referenceId, AcadGeometryConverter.ToAcad(offset)));
        }

        // 2) Shift the definition's entities so the new base point lands on
        //    the definition origin. Attribute definitions move with them.
        var shift = Matrix3d.Displacement(
            AcadGeometryConverter.ToAcad(
                BlockBasePointCalculator.CalculateDefinitionShift(
                    origin,
                    newBase)));

        int entityCount = 0;

        foreach (ObjectId entityId in definition)
        {
            var entity = (Entity)transaction.GetObject(
                entityId,
                OpenMode.ForWrite,
                openErased: false,
                forceOpenOnLockedLayer: true);

            entity.TransformBy(shift);
            entityCount++;
        }

        // 3) Move each reference's insertion point. Position is set directly
        //    (not TransformBy) so attribute references, which already hold
        //    world coordinates, stay where they are.
        foreach (var (id, offset) in referenceUpdates)
        {
            var reference = (BlockReference)transaction.GetObject(
                id,
                OpenMode.ForWrite,
                openErased: false,
                forceOpenOnLockedLayer: true);

            reference.Position += offset;
        }

        return new BasePointChangeResult(entityCount, referenceUpdates.Count);
    }
}
