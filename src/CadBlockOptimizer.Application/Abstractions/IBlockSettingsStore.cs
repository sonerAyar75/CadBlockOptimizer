using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Scaling;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Reads and writes the definition settings of a block (units, uniform
/// scaling, explodable) and the units of the drawing.
/// </summary>
public interface IBlockSettingsStore
{
    /// <summary>Reads the units of the drawing (<c>INSUNITS</c>).</summary>
    /// <returns>The drawing units.</returns>
    DrawingUnit GetDrawingUnits();

    /// <summary>Reads the settings of a block definition.</summary>
    /// <param name="definition">The definition.</param>
    /// <returns>The settings.</returns>
    BlockDefinitionSettings GetSettings(BlockDefinitionInfo definition);

    /// <summary>
    /// Writes the settings of a block definition and, for a dynamic block, of
    /// its anonymous representations. Existing references are not rescaled.
    /// </summary>
    /// <param name="definition">The definition.</param>
    /// <param name="settings">The new settings.</param>
    /// <exception cref="BlockEditException">The definition could not be modified.</exception>
    void SetSettings(BlockDefinitionInfo definition, BlockDefinitionSettings settings);
}
