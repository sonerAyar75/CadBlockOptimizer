using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Infrastructure.AutoCad.Blocks;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>
/// Flattens a block definition by handing each of its entities to the first
/// matching <see cref="IEntityFlattener"/>.
/// </summary>
/// <remarks>
/// After the definition, the attribute references of every reference are
/// moved onto the same plane (in block coordinates), because they are copies
/// that a definition change does not update. For a dynamic block the
/// anonymous representations are regenerated from the changed definition.
/// </remarks>
public sealed class AcadBlockContentFlattener : IBlockContentFlattener
{
    private readonly Database _database;
    private readonly IReadOnlyList<IEntityFlattener> _flatteners;

    /// <summary>Initializes the flattener.</summary>
    /// <param name="database">The drawing database.</param>
    /// <param name="flatteners">The entity flatteners, specific ones first.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public AcadBlockContentFlattener(Database database, IEnumerable<IEntityFlattener> flatteners)
    {
        ArgumentNullException.ThrowIfNull(database);
        ArgumentNullException.ThrowIfNull(flatteners);

        _database = database;
        _flatteners = flatteners.ToList();
    }

    /// <inheritdoc />
    public FlattenResult Flatten(BlockDefinitionInfo definition, double elevation)
    {
        ArgumentNullException.ThrowIfNull(definition);

        using Transaction transaction = _database.TransactionManager.StartTransaction();

        var record = (BlockTableRecord)transaction.GetObject(
            AcadObjectIdMapper.ToAcad(_database, definition.Id),
            OpenMode.ForRead);

        int flattened = 0, alreadyFlat = 0, skipped = 0;

        foreach (ObjectId entityId in record)
        {
            var entity = (Entity)transaction.GetObject(
                entityId,
                OpenMode.ForWrite,
                openErased: false,
                forceOpenOnLockedLayer: true);

            FlattenOutcome outcome = _flatteners.FirstOrDefault(f => f.CanFlatten(entity))?.Flatten(entity, elevation)
                ?? FlattenOutcome.Skipped;

            switch (outcome)
            {
                case FlattenOutcome.Flattened:
                    flattened++;
                    break;
                case FlattenOutcome.AlreadyFlat:
                    alreadyFlat++;
                    break;
                default:
                    skipped++;
                    break;
            }
        }

        if (record.IsDynamicBlock && flattened > 0)
        {
            record.UpgradeOpen();
            record.UpdateAnonymousBlocks();
        }

        foreach (ObjectId referenceId in BlockReferenceFinder.FindReferenceIds(transaction, record))
        {
            FlattenAttributes(transaction, referenceId, elevation);
        }

        transaction.Commit();
        return new FlattenResult(flattened, alreadyFlat, skipped);
    }

    private static void FlattenAttributes(Transaction transaction, ObjectId referenceId, double elevation)
    {
        var reference = (BlockReference)transaction.GetObject(referenceId, OpenMode.ForRead);
        Matrix3d blockToOwner = reference.BlockTransform;
        Matrix3d ownerToBlock = blockToOwner.Inverse();

        foreach (ObjectId attributeId in reference.AttributeCollection)
        {
            var attribute = (AttributeReference)transaction.GetObject(attributeId, OpenMode.ForRead);

            // Work in block coordinates, where the target plane is Z = elevation.
            if (!Elevation.IsHorizontal(attribute.Normal.TransformBy(ownerToBlock)))
            {
                continue;
            }

            double localZ = attribute.Position.TransformBy(ownerToBlock).Z;

            if (Elevation.IsAt(localZ, elevation))
            {
                continue;
            }

            Vector3d offset = new Vector3d(0, 0, elevation - localZ).TransformBy(blockToOwner);

            attribute = (AttributeReference)transaction.GetObject(
                attributeId,
                OpenMode.ForWrite,
                openErased: false,
                forceOpenOnLockedLayer: true);

            attribute.TransformBy(Matrix3d.Displacement(offset));
        }
    }
}
