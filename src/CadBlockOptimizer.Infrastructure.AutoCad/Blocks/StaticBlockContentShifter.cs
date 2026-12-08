using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Blocks;

/// <summary>
/// Shifts the contents of a static (non-dynamic) block by transforming every
/// entity of the definition directly in the database.
/// </summary>
/// <remarks>
/// <see cref="Entity.TransformBy(Matrix3d)"/> works for every entity type,
/// including attribute definitions and nested block references, so no
/// type-specific code is needed.
/// </remarks>
public sealed class StaticBlockContentShifter : IBlockContentShifter
{
    private readonly Database _database;

    /// <summary>Initializes a shifter over a database.</summary>
    /// <param name="database">The drawing database.</param>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public StaticBlockContentShifter(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <inheritdoc />
    public bool CanShift(BlockDefinitionInfo definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return !definition.IsDynamic;
    }

    /// <inheritdoc />
    public void Shift(BlockDefinitionInfo definition, Vector3D offset)
    {
        ArgumentNullException.ThrowIfNull(definition);

        Matrix3d displacement = Matrix3d.Displacement(AcadGeometryConverter.ToAcad(offset));

        using Transaction transaction = _database.TransactionManager.StartTransaction();

        var record = (BlockTableRecord)transaction.GetObject(
            AcadObjectIdMapper.ToAcad(_database, definition.Id),
            OpenMode.ForRead);

        foreach (ObjectId entityId in record)
        {
            var entity = (Entity)transaction.GetObject(
                entityId,
                OpenMode.ForWrite,
                openErased: false,
                forceOpenOnLockedLayer: true);

            entity.TransformBy(displacement);
        }

        transaction.Commit();
    }
}
