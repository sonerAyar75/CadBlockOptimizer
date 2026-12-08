using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Application.BasePoints;

/// <summary>
/// Input of <see cref="ChangeBasePointUseCase"/>.
/// </summary>
/// <param name="ReferenceId">The block reference the user picked.</param>
/// <param name="NewBasePoint">
/// The new base point, in the coordinates of the space that owns the picked
/// reference (WCS for references in model or paper space).
/// </param>
/// <param name="FlattenContents">
/// When <see langword="true"/>, the block contents are also flattened onto the
/// plane of the current base point, and the Z of the picked point is ignored
/// so the base point stays on that plane.
/// </param>
public sealed record ChangeBasePointRequest(
    CadObjectId ReferenceId,
    Point3D NewBasePoint,
    bool FlattenContents = false);
