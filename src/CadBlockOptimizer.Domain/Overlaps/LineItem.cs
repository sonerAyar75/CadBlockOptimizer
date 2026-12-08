using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Overlaps;

/// <summary>A line of a block definition, as seen by <see cref="CollinearLineMerger"/>.</summary>
/// <param name="Index">Identifies the line to the caller; the lowest index of a merged group is kept.</param>
/// <param name="Start">The start point.</param>
/// <param name="End">The end point.</param>
/// <param name="PropertyKey">Lines are only merged when their keys are equal (same layer, color, linetype and so on).</param>
public sealed record LineItem(int Index, Point3D Start, Point3D End, string PropertyKey);
