using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using AcadException = Autodesk.AutoCAD.Runtime.Exception;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Blocks;

/// <summary>
/// Scales the contents of a static block about its base point and resets the
/// scale of its references to 1.
/// </summary>
/// <remarks>
/// Reference scale factors are set as a property rather than through
/// <c>TransformBy</c>, so attribute references keep their position and size.
/// References inside dynamic block definitions trigger a regeneration of that
/// block's anonymous representations.
/// </remarks>
public sealed class AcadBlockScaleNormalizer : IBlockScaleNormalizer
{
    private readonly Database _database;

    /// <summary>Initializes the normalizer.</summary>
    /// <param name="database">The drawing database.</param>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public AcadBlockScaleNormalizer(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <inheritdoc />
    public int Normalize(BlockDefinitionInfo definition, double factor, IReadOnlyCollection<CadObjectId> referenceIds)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(referenceIds);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(factor);

        if (definition.IsDynamic)
        {
            throw new BlockEditException($"Block '{definition.Name}' is a dynamic block; its reference scale cannot be normalized.");
        }

        using Transaction transaction = _database.TransactionManager.StartTransaction();
        var record = (BlockTableRecord)transaction.GetObject(AcadObjectIdMapper.ToAcad(_database, definition.Id), OpenMode.ForRead);
        Matrix3d scaling = Matrix3d.Scaling(factor, record.Origin);

        foreach (ObjectId entityId in record)
        {
            var entity = (Entity)transaction.GetObject(entityId, OpenMode.ForWrite, openErased: false, forceOpenOnLockedLayer: true);

            try
            {
                entity.TransformBy(scaling);
            }
            catch (AcadException exception)
            {
                throw new BlockEditException(
                    $"A {entity.GetType().Name} in block '{definition.Name}' cannot be scaled ({exception.ErrorStatus}).",
                    exception);
            }
        }

        var changedOwners = new HashSet<ObjectId>();

        foreach (CadObjectId referenceId in referenceIds)
        {
            var reference = (BlockReference)transaction.GetObject(
                AcadObjectIdMapper.ToAcad(_database, referenceId),
                OpenMode.ForWrite,
                openErased: false,
                forceOpenOnLockedLayer: true);

            reference.ScaleFactors = new Scale3d(1);
            changedOwners.Add(reference.OwnerId);
        }

        foreach (ObjectId ownerId in changedOwners)
        {
            var owner = (BlockTableRecord)transaction.GetObject(ownerId, OpenMode.ForRead);

            if (owner.IsDynamicBlock)
            {
                owner.UpgradeOpen();
                owner.UpdateAnonymousBlocks();
            }
        }

        transaction.Commit();
        return referenceIds.Count;
    }
}
