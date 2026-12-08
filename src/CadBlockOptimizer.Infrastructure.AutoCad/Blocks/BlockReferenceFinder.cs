using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Blocks;

/// <summary>Finds every reference that displays a block definition.</summary>
internal static class BlockReferenceFinder
{
    /// <summary>
    /// Returns the direct references of <paramref name="definition"/> in all
    /// layouts and nested blocks, plus, for a dynamic block, the references of
    /// its anonymous representations.
    /// </summary>
    /// <param name="transaction">The open transaction.</param>
    /// <param name="definition">The definition, opened for read.</param>
    /// <returns>The reference ids.</returns>
    public static IEnumerable<ObjectId> FindReferenceIds(Transaction transaction, BlockTableRecord definition)
    {
        foreach (ObjectId referenceId in definition.GetBlockReferenceIds(directOnly: true, forceValidity: false))
        {
            yield return referenceId;
        }

        if (!definition.IsDynamicBlock)
        {
            yield break;
        }

        // Modified dynamic references display an anonymous copy (*U...) of the definition.
        foreach (ObjectId representationId in definition.GetAnonymousBlockIds())
        {
            var representation = (BlockTableRecord)transaction.GetObject(representationId, OpenMode.ForRead);

            foreach (ObjectId referenceId in representation.GetBlockReferenceIds(directOnly: true, forceValidity: false))
            {
                yield return referenceId;
            }
        }
    }
}
