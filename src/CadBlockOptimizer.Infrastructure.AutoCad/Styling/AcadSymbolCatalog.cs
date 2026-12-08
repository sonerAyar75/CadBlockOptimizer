using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Styling;

/// <summary>Lists the layers and linetypes of a drawing, for selection lists in the user interface.</summary>
public sealed class AcadSymbolCatalog
{
    private readonly Database _database;

    /// <summary>Initializes the catalog.</summary>
    /// <param name="database">The drawing database.</param>
    /// <exception cref="ArgumentNullException"><paramref name="database"/> is <see langword="null"/>.</exception>
    public AcadSymbolCatalog(Database database)
    {
        ArgumentNullException.ThrowIfNull(database);
        _database = database;
    }

    /// <summary>Gets the names of the drawing's own layers (xref layers excluded), sorted.</summary>
    /// <returns>The layer names.</returns>
    public IReadOnlyList<string> GetLayerNames() => Read(_database.LayerTableId);

    /// <summary>Gets the names of the loaded linetypes, including ByLayer and ByBlock, sorted.</summary>
    /// <returns>The linetype names.</returns>
    public IReadOnlyList<string> GetLinetypeNames() => Read(_database.LinetypeTableId);

    /// <summary>Gets the name of the layer of an object.</summary>
    /// <param name="objectId">The object, for example the picked block reference.</param>
    /// <returns>The layer name.</returns>
    public string GetLayerOf(ObjectId objectId)
    {
        using Transaction transaction = _database.TransactionManager.StartTransaction();
        string layer = ((Entity)transaction.GetObject(objectId, OpenMode.ForRead)).Layer;
        transaction.Commit();
        return layer;
    }

    /// <summary>Determines whether a name is a valid layer or linetype name.</summary>
    /// <param name="name">The name to check.</param>
    /// <returns><see langword="true"/> when AutoCAD accepts the name.</returns>
    public static bool IsValidSymbolName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        try
        {
            SymbolUtilityServices.ValidateSymbolName(name.Trim(), allowVerticalBar: false);
            return true;
        }
        catch (Autodesk.AutoCAD.Runtime.Exception)
        {
            return false;
        }
    }

    private List<string> Read(ObjectId tableId)
    {
        using Transaction transaction = _database.TransactionManager.StartTransaction();
        List<string> names = SymbolTables.GetNames(transaction, tableId);
        transaction.Commit();
        return names;
    }
}
