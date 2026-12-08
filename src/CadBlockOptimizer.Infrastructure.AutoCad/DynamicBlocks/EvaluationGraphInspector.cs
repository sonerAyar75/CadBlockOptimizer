using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.DynamicBlocks;

/// <summary>
/// Inspects the evaluation graph that stores a dynamic block's parameters,
/// grips and actions.
/// </summary>
/// <remarks>
/// The graph is kept under the <c>ACAD_ENHANCEDBLOCK</c> key of the block
/// definition's extension dictionary. Its nodes are found with
/// <see cref="OwnershipCollectingFiler"/>; the inspection is read-only.
/// </remarks>
internal static class EvaluationGraphInspector
{
    private const string GraphKey = "ACAD_ENHANCEDBLOCK";
    private const string BasePointParameterClass = "AcDbBlockBasepointParameter";

    /// <summary>
    /// Determines whether a dynamic block contains a Base Point parameter.
    /// </summary>
    /// <param name="transaction">An open transaction.</param>
    /// <param name="definition">The dynamic block definition.</param>
    /// <returns><see langword="true"/> when a Base Point parameter is present.</returns>
    public static bool HasBasePointParameter(Transaction transaction, BlockTableRecord definition) =>
        GetNodeClassNames(transaction, definition).Contains(BasePointParameterClass, StringComparer.Ordinal);

    /// <summary>
    /// Lists the ObjectARX class names of all objects owned by the evaluation graph.
    /// </summary>
    /// <param name="transaction">An open transaction.</param>
    /// <param name="definition">The block definition.</param>
    /// <returns>The class names; empty when the block has no evaluation graph.</returns>
    public static IReadOnlyList<string> GetNodeClassNames(Transaction transaction, BlockTableRecord definition)
    {
        if (definition.ExtensionDictionary.IsNull)
        {
            return [];
        }

        var dictionary = (DBDictionary)transaction.GetObject(definition.ExtensionDictionary, OpenMode.ForRead);

        if (!dictionary.Contains(GraphKey))
        {
            return [];
        }

        return CollectOwned(transaction, dictionary.GetAt(GraphKey))
            .Select(id => transaction.GetObject(id, OpenMode.ForRead).GetRXClass().Name)
            .ToList();
    }

    private static List<ObjectId> CollectOwned(Transaction transaction, ObjectId root)
    {
        var owned = new List<ObjectId>();
        var visited = new HashSet<ObjectId> { root };
        var pending = new Queue<ObjectId>();
        pending.Enqueue(root);

        while (pending.Count > 0)
        {
            DBObject current = transaction.GetObject(pending.Dequeue(), OpenMode.ForRead);
            var filer = new OwnershipCollectingFiler();
            current.DwgOut(filer);

            foreach (ObjectId child in filer.OwnedIds)
            {
                if (!child.IsErased && visited.Add(child))
                {
                    owned.Add(child);
                    pending.Enqueue(child);
                }
            }
        }

        return owned;
    }
}
