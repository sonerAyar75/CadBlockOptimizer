using Autodesk.AutoCAD.DatabaseServices;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Scaling;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using AcadBlockScaling = Autodesk.AutoCAD.DatabaseServices.BlockScaling;
using BlockScaling = CadBlockOptimizer.Domain.Scaling.BlockScaling;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Blocks;

/// <summary>
/// Reads and writes block units, uniform scaling and the explodable flag,
/// and the drawing units (<c>INSUNITS</c>).
/// </summary>
public sealed class AcadBlockSettingsStore : IBlockSettingsStore
{
    private readonly Database _database;

    /// <summary>Initializes the store.</summary>
    /// <param name="database">The drawing database.</param>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public AcadBlockSettingsStore(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <inheritdoc />
    public DrawingUnit GetDrawingUnits() => (DrawingUnit)(int)_database.Insunits;

    /// <inheritdoc />
    public BlockDefinitionSettings GetSettings(BlockDefinitionInfo definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        using Transaction transaction = _database.TransactionManager.StartTransaction();
        var record = (BlockTableRecord)transaction.GetObject(AcadObjectIdMapper.ToAcad(_database, definition.Id), OpenMode.ForRead);

        var settings = new BlockDefinitionSettings(
            (DrawingUnit)(int)record.Units,
            record.BlockScaling == AcadBlockScaling.Uniform ? BlockScaling.Uniform : BlockScaling.Any,
            record.Explodable);

        transaction.Commit();
        return settings;
    }

    /// <inheritdoc />
    /// <remarks>
    /// The anonymous representations of a dynamic block get the same settings,
    /// so the references that display them behave like the definition.
    /// </remarks>
    public void SetSettings(BlockDefinitionInfo definition, BlockDefinitionSettings settings)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(settings);

        using Transaction transaction = _database.TransactionManager.StartTransaction();
        var record = (BlockTableRecord)transaction.GetObject(AcadObjectIdMapper.ToAcad(_database, definition.Id), OpenMode.ForWrite);

        Apply(record, settings);

        if (record.IsDynamicBlock)
        {
            foreach (ObjectId anonymousId in record.GetAnonymousBlockIds())
            {
                Apply((BlockTableRecord)transaction.GetObject(anonymousId, OpenMode.ForWrite), settings);
            }
        }

        transaction.Commit();
    }

    private static void Apply(BlockTableRecord record, BlockDefinitionSettings settings)
    {
        record.Units = (UnitsValue)(int)settings.Units;
        record.BlockScaling = settings.Scaling == BlockScaling.Uniform ? AcadBlockScaling.Uniform : AcadBlockScaling.Any;
        record.Explodable = settings.Explodable;
    }
}
