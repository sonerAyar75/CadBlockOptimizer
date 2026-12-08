using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// An instruction to move one reference's insertion point.
/// </summary>
/// <param name="ReferenceId">The reference to move.</param>
/// <param name="Offset">The displacement, in the coordinates of the space that owns the reference.</param>
public sealed record InsertionPointMove(CadObjectId ReferenceId, Vector3D Offset);
