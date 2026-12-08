using CadBlockOptimizer.Domain.Blocks;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Read access to the blocks of the active drawing.
/// </summary>
public interface IBlockReader
{
    /// <summary>Reads one block reference.</summary>
    /// <param name="referenceId">The reference to read.</param>
    /// <returns>A snapshot of the reference.</returns>
    /// <exception cref="BlockEditException">The object does not exist or is not a block reference.</exception>
    BlockReferenceInfo GetReference(CadObjectId referenceId);

    /// <summary>Reads one block definition.</summary>
    /// <param name="definitionId">The definition to read.</param>
    /// <returns>A snapshot of the definition.</returns>
    /// <exception cref="BlockEditException">The object does not exist or is not a block definition.</exception>
    BlockDefinitionInfo GetDefinition(CadObjectId definitionId);

    /// <summary>
    /// Lists every reference that displays the definition: in all layouts,
    /// nested inside other blocks and, for dynamic blocks, through their
    /// anonymous representations.
    /// </summary>
    /// <param name="definition">The definition whose references are wanted.</param>
    /// <returns>Snapshots of the references; empty when the block is not inserted.</returns>
    IReadOnlyList<BlockReferenceInfo> GetReferences(BlockDefinitionInfo definition);
}
