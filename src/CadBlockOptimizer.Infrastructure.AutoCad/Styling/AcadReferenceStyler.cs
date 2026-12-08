using Autodesk.AutoCAD.DatabaseServices;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Styling;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Styling;

/// <summary>
/// Applies layer, color, linetype and lineweight to block references.
/// </summary>
/// <remarks>
/// When a reference changes layer, attribute references that shared its
/// previous layer follow it; attributes on their own layer stay there.
/// References inside dynamic block definitions trigger a regeneration of that
/// block's anonymous representations, so displayed copies match.
/// </remarks>
public sealed class AcadReferenceStyler : IReferenceStyler
{
    private readonly Database _database;

    /// <summary>Initializes the styler.</summary>
    /// <param name="database">The drawing database.</param>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public AcadReferenceStyler(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <inheritdoc />
    public int Apply(IReadOnlyCollection<CadObjectId> referenceIds, ObjectStyle style)
    {
        ArgumentNullException.ThrowIfNull(referenceIds);
        ArgumentNullException.ThrowIfNull(style);

        if (referenceIds.Count == 0 || style.IsEmpty)
        {
            return 0;
        }

        using Transaction transaction = _database.TransactionManager.StartTransaction();

        ResolvedStyle target = ResolvedStyle.Resolve(transaction, _database, style);
        var changedOwners = new HashSet<ObjectId>();
        int changed = 0;

        foreach (CadObjectId referenceId in referenceIds)
        {
            ObjectId id = AcadObjectIdMapper.ToAcad(_database, referenceId);

            if (!target.ApplyTo(transaction, id, out ObjectId previousLayerId))
            {
                continue;
            }

            changed++;
            var reference = (BlockReference)transaction.GetObject(id, OpenMode.ForRead);
            changedOwners.Add(reference.OwnerId);

            if (target.LayerId is { } layerId && layerId != previousLayerId)
            {
                MoveAttributesWithReference(transaction, reference, previousLayerId, layerId);
            }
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
        return changed;
    }

    private static void MoveAttributesWithReference(
        Transaction transaction,
        BlockReference reference,
        ObjectId previousLayerId,
        ObjectId layerId)
    {
        foreach (ObjectId attributeId in reference.AttributeCollection)
        {
            var attribute = (AttributeReference)transaction.GetObject(attributeId, OpenMode.ForRead);

            if (attribute.LayerId == previousLayerId)
            {
                attribute = (AttributeReference)transaction.GetObject(
                    attributeId,
                    OpenMode.ForWrite,
                    openErased: false,
                    forceOpenOnLockedLayer: true);
                attribute.LayerId = layerId;
            }
        }
    }
}
