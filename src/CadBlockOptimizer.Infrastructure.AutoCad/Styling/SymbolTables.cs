using Autodesk.AutoCAD.DatabaseServices;
using CadBlockOptimizer.Application.Abstractions;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Styling;

/// <summary>Looks up and creates layers and linetypes.</summary>
internal static class SymbolTables
{
    /// <summary>Returns the id of a layer, creating it with default properties when missing.</summary>
    /// <param name="transaction">The open transaction.</param>
    /// <param name="database">The drawing database.</param>
    /// <param name="name">The layer name.</param>
    /// <returns>The layer id.</returns>
    /// <exception cref="BlockEditException">The name is not a valid layer name.</exception>
    public static ObjectId EnsureLayer(Transaction transaction, Database database, string name)
    {
        var layers = (LayerTable)transaction.GetObject(database.LayerTableId, OpenMode.ForRead);

        if (layers.Has(name))
        {
            return layers[name];
        }

        try
        {
            SymbolUtilityServices.ValidateSymbolName(name, allowVerticalBar: false);
        }
        catch (Autodesk.AutoCAD.Runtime.Exception exception)
        {
            throw new BlockEditException($"'{name}' is not a valid layer name.", exception);
        }

        // The transaction owns the new record once it is added; do not dispose it here.
        var layer = new LayerTableRecord { Name = name };
        layers.UpgradeOpen();
        ObjectId id = layers.Add(layer);
        transaction.AddNewlyCreatedDBObject(layer, add: true);
        return id;
    }

    /// <summary>Returns the id of a loaded linetype.</summary>
    /// <param name="transaction">The open transaction.</param>
    /// <param name="database">The drawing database.</param>
    /// <param name="name">The linetype name, including ByLayer and ByBlock.</param>
    /// <returns>The linetype id.</returns>
    /// <exception cref="BlockEditException">The linetype is not loaded in the drawing.</exception>
    public static ObjectId GetLinetype(Transaction transaction, Database database, string name)
    {
        var linetypes = (LinetypeTable)transaction.GetObject(database.LinetypeTableId, OpenMode.ForRead);

        return linetypes.Has(name)
            ? linetypes[name]
            : throw new BlockEditException($"Linetype '{name}' is not loaded in the drawing. Load it with LINETYPE first.");
    }

    /// <summary>Lists the names of the records in a symbol table, sorted.</summary>
    /// <param name="transaction">The open transaction.</param>
    /// <param name="tableId">The table, for example the layer table.</param>
    /// <returns>The names, in ordinal case-insensitive order.</returns>
    public static List<string> GetNames(Transaction transaction, ObjectId tableId)
    {
        var table = (SymbolTable)transaction.GetObject(tableId, OpenMode.ForRead);
        var names = new List<string>();

        foreach (ObjectId recordId in table)
        {
            var record = (SymbolTableRecord)transaction.GetObject(recordId, OpenMode.ForRead);

            if (!record.IsErased && !record.IsDependent)
            {
                names.Add(record.Name);
            }
        }

        names.Sort(StringComparer.OrdinalIgnoreCase);
        return names;
    }
}
