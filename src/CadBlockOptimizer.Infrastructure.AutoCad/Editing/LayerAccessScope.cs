using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Editing;

/// <summary>
/// Temporarily unlocks and thaws the layers used by a block definition's
/// entities, and restores them when disposed.
/// </summary>
/// <remarks>
/// Selections such as <c>MOVE ALL</c> skip objects on locked or frozen layers.
/// Leaving those objects behind would break the block, so their layers are
/// opened for the duration of the edit.
/// </remarks>
public sealed class LayerAccessScope : IDisposable
{
    private readonly Database _database;
    private readonly List<ObjectId> _unlocked = [];
    private readonly List<ObjectId> _thawed = [];
    private bool _disposed;

    private LayerAccessScope(Database database)
    {
        _database = database;
    }

    /// <summary>Opens the layers used by a block definition.</summary>
    /// <param name="database">The drawing database.</param>
    /// <param name="definitionId">The block definition.</param>
    /// <returns>A scope that restores the layer states when disposed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public static LayerAccessScope Open(Database database, ObjectId definitionId)
    {
        ArgumentNullException.ThrowIfNull(database);

        var scope = new LayerAccessScope(database);
        using Transaction transaction = database.TransactionManager.StartTransaction();

        var definition = (BlockTableRecord)transaction.GetObject(definitionId, OpenMode.ForRead);
        var layerIds = new HashSet<ObjectId>();

        foreach (ObjectId entityId in definition)
        {
            layerIds.Add(((Entity)transaction.GetObject(entityId, OpenMode.ForRead)).LayerId);
        }

        foreach (ObjectId layerId in layerIds)
        {
            var layer = (LayerTableRecord)transaction.GetObject(layerId, OpenMode.ForRead);

            if (layer.IsLocked)
            {
                layer.UpgradeOpen();
                layer.IsLocked = false;
                scope._unlocked.Add(layerId);
            }

            if (layer.IsFrozen)
            {
                layer.UpgradeOpen();
                layer.IsFrozen = false;
                scope._thawed.Add(layerId);
            }
        }

        transaction.Commit();
        return scope;
    }

    /// <summary>Restores the original lock and freeze states.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (_unlocked.Count == 0 && _thawed.Count == 0)
        {
            return;
        }

        using Transaction transaction = _database.TransactionManager.StartTransaction();

        foreach (ObjectId layerId in _unlocked)
        {
            ((LayerTableRecord)transaction.GetObject(layerId, OpenMode.ForWrite)).IsLocked = true;
        }

        foreach (ObjectId layerId in _thawed)
        {
            ((LayerTableRecord)transaction.GetObject(layerId, OpenMode.ForWrite)).IsFrozen = true;
        }

        transaction.Commit();
    }
}
