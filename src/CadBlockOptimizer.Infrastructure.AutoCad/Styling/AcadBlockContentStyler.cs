using Autodesk.AutoCAD.DatabaseServices;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Styling;
using CadBlockOptimizer.Infrastructure.AutoCad.Blocks;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Styling;

/// <summary>
/// Sets color, layer, linetype and lineweight of every entity in a block
/// definition, and of the attribute references of every reference.
/// </summary>
/// <remarks>
/// Dynamic definitions are changed directly; their anonymous representations
/// are then regenerated so modified references show the new properties.
/// Nested block references inside the definition are entities too, so they
/// receive the same properties.
/// </remarks>
public sealed class AcadBlockContentStyler : IBlockContentStyler
{
    private readonly Database _database;

    /// <summary>Initializes the styler.</summary>
    /// <param name="database">The drawing database.</param>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public AcadBlockContentStyler(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <inheritdoc />
    public int Apply(BlockDefinitionInfo definition, ObjectStyle style)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(style);

        using Transaction transaction = _database.TransactionManager.StartTransaction();

        ResolvedStyle target = ResolvedStyle.Resolve(transaction, _database, style);

        var record = (BlockTableRecord)transaction.GetObject(
            AcadObjectIdMapper.ToAcad(_database, definition.Id),
            OpenMode.ForRead);

        int changed = 0;

        foreach (ObjectId entityId in record)
        {
            if (target.ApplyTo(transaction, entityId, out _))
            {
                changed++;
            }
        }

        if (record.IsDynamicBlock && changed > 0)
        {
            record.UpgradeOpen();
            record.UpdateAnonymousBlocks();
        }

        foreach (ObjectId referenceId in BlockReferenceFinder.FindReferenceIds(transaction, record))
        {
            var reference = (BlockReference)transaction.GetObject(referenceId, OpenMode.ForRead);

            foreach (ObjectId attributeId in reference.AttributeCollection)
            {
                target.ApplyTo(transaction, attributeId, out _);
            }
        }

        transaction.Commit();
        return changed;
    }
}
