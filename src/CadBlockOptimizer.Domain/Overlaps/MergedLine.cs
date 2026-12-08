using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Overlaps;

/// <summary>The outcome for a group of overlapping lines: one line is extended, the others are removed.</summary>
/// <param name="KeptIndex">The line that stays, with new end points.</param>
/// <param name="Start">The new start point of the kept line.</param>
/// <param name="End">The new end point of the kept line.</param>
/// <param name="RemovedIndices">The lines to delete.</param>
public sealed record MergedLine(int KeptIndex, Point3D Start, Point3D End, IReadOnlyList<int> RemovedIndices);
