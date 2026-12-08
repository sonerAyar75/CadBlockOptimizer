using Autodesk.AutoCAD.DatabaseServices;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using CadBlockOptimizer.Infrastructure.AutoCad.DynamicBlocks;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Blocks;

/// <summary>
/// Reads blocks from, and moves reference insertion points in, an AutoCAD database.
/// </summary>
public sealed class AcadBlockRepository : IBlockReader, IReferenceMover
{
    private readonly Database _database;

    /// <summary>Initializes a repository over a database.</summary>
    /// <param name="database">The drawing database.</param>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public AcadBlockRepository(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <inheritdoc />
    /// <remarks>
    /// For a dynamic block the reported definition is the dynamic definition,
    /// not the anonymous representation the reference currently displays.
    /// </remarks>
    public BlockReferenceInfo GetReference(CadObjectId referenceId)
    {
        using Transaction transaction = _database.TransactionManager.StartTransaction();

        if (transaction.GetObject(AcadObjectIdMapper.ToAcad(_database, referenceId), OpenMode.ForRead) is not BlockReference reference)
        {
            throw new BlockEditException($"Object '{referenceId}' is not a block reference.");
        }

        ObjectId definitionId = reference.IsDynamicBlock
            ? reference.DynamicBlockTableRecord
            : reference.BlockTableRecord;

        var info = ToInfo(transaction, reference, definitionId);
        transaction.Commit();
        return info;
    }

    /// <inheritdoc />
    public BlockDefinitionInfo GetDefinition(CadObjectId definitionId)
    {
        using Transaction transaction = _database.TransactionManager.StartTransaction();

        if (transaction.GetObject(AcadObjectIdMapper.ToAcad(_database, definitionId), OpenMode.ForRead) is not BlockTableRecord definition)
        {
            throw new BlockEditException($"Object '{definitionId}' is not a block definition.");
        }

        var info = new BlockDefinitionInfo(
            definitionId,
            definition.Name,
            AcadGeometryConverter.ToDomain(definition.Origin),
            GetTraits(transaction, definition));

        transaction.Commit();
        return info;
    }

    /// <inheritdoc />
    public IReadOnlyList<BlockReferenceInfo> GetReferences(BlockDefinitionInfo definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        using Transaction transaction = _database.TransactionManager.StartTransaction();

        ObjectId definitionId = AcadObjectIdMapper.ToAcad(_database, definition.Id);
        var record = (BlockTableRecord)transaction.GetObject(definitionId, OpenMode.ForRead);

        var references = BlockReferenceFinder.FindReferenceIds(transaction, record)
            .Select(referenceId => ToInfo(transaction, (BlockReference)transaction.GetObject(referenceId, OpenMode.ForRead), definitionId))
            .ToList();

        transaction.Commit();
        return references;
    }

    /// <inheritdoc />
    public void MoveInsertionPoints(IReadOnlyCollection<InsertionPointMove> moves)
    {
        ArgumentNullException.ThrowIfNull(moves);

        using Transaction transaction = _database.TransactionManager.StartTransaction();

        foreach (InsertionPointMove move in moves)
        {
            var reference = (BlockReference)transaction.GetObject(
                AcadObjectIdMapper.ToAcad(_database, move.ReferenceId),
                OpenMode.ForWrite,
                openErased: false,
                forceOpenOnLockedLayer: true);

            // Setting Position (instead of TransformBy) leaves attribute
            // references in place, which is exactly what keeps them visually still.
            reference.Position += AcadGeometryConverter.ToAcad(move.Offset);
        }

        transaction.Commit();
    }

    private static BlockReferenceInfo ToInfo(Transaction transaction, BlockReference reference, ObjectId definitionId) => new(
        AcadObjectIdMapper.ToDomain(reference.ObjectId),
        AcadObjectIdMapper.ToDomain(definitionId),
        AcadGeometryConverter.ToDomain(reference.BlockTransform),
        IsNested: !((BlockTableRecord)transaction.GetObject(reference.OwnerId, OpenMode.ForRead)).IsLayout);

    private static BlockTraits GetTraits(Transaction transaction, BlockTableRecord definition)
    {
        var traits = BlockTraits.None;

        if (definition.IsLayout)
        {
            traits |= BlockTraits.Layout;
        }

        if (definition.IsFromExternalReference || definition.IsDependent)
        {
            traits |= BlockTraits.ExternalReference;
        }

        if (definition.IsAnonymous)
        {
            traits |= BlockTraits.Anonymous;
        }

        if (definition.IsDynamicBlock)
        {
            traits |= BlockTraits.Dynamic;

            if (EvaluationGraphInspector.HasBasePointParameter(transaction, definition))
            {
                traits |= BlockTraits.HasBasePointParameter;
            }
        }

        return traits;
    }
}
