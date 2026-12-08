namespace CadBlockOptimizer.Domain.Scaling;

/// <summary>
/// The settings of a block definition that AutoCAD shows in the Block
/// Definition dialog: units, uniform scaling and whether it can be exploded.
/// </summary>
/// <param name="Units">The block units, used to scale the block when it is inserted.</param>
/// <param name="Scaling">How its references may be scaled.</param>
/// <param name="Explodable">Whether its references can be exploded.</param>
public sealed record BlockDefinitionSettings(DrawingUnit Units, BlockScaling Scaling, bool Explodable);
