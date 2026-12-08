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
/// plane of the base point. Unless <paramref name="ZeroBasePointZ"/> is set,
/// the Z of the picked point is ignored so the base point keeps its elevation.
/// </param>
/// <param name="ZeroBasePointZ">
/// When <see langword="true"/>, the Z of the new base point is set to 0 in
/// block coordinates, so the base point lies on the XY plane of the block.
/// Intended for 2D drawings, where an object snap can pick up a stray Z value.
/// </param>
public sealed record ChangeBasePointRequest(
    CadObjectId ReferenceId,
    Point3D NewBasePoint,
    bool FlattenContents = false,
    bool ZeroBasePointZ = false);
