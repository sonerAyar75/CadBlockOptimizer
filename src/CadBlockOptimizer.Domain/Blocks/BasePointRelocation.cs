using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Blocks;

/// <summary>
/// The arithmetic of moving a block's base point without moving anything in
/// the drawing.
/// </summary>
/// <remarks>
/// A reference displays block point <c>p</c> at
/// <c>T(p) = P + L(p - B)</c>, where <c>B</c> is the base point, <c>P</c> the
/// insertion point and <c>L</c> the rotation and scale.
/// The relocation does two things:
/// <list type="number">
/// <item><description>
/// Every object in the definition is shifted by <see cref="DefinitionShift"/>
/// (<c>B - N</c>), so the chosen point <c>N</c> lands on <c>B</c>.
/// </description></item>
/// <item><description>
/// Every reference's insertion point moves by
/// <see cref="GetInsertionOffset(Transform3D)"/> (<c>L(N - B)</c>).
/// </description></item>
/// </list>
/// Then <c>P + L(N - B) + L(p + (B - N) - B) = P + L(p - B)</c>: every object
/// keeps its world position and the insertion point sits on <c>T(N)</c>.
/// </remarks>
public sealed class BasePointRelocation
{
    /// <summary>Initializes a new relocation.</summary>
    /// <param name="currentBasePoint">The current base point, in block coordinates.</param>
    /// <param name="newBasePoint">The point that becomes the base point, in block coordinates.</param>
    public BasePointRelocation(Point3D currentBasePoint, Point3D newBasePoint)
    {
        CurrentBasePoint = currentBasePoint;
        NewBasePoint = newBasePoint;
    }

    /// <summary>Gets the current base point, in block coordinates.</summary>
    public Point3D CurrentBasePoint { get; }

    /// <summary>Gets the point that becomes the base point, in block coordinates.</summary>
    public Point3D NewBasePoint { get; }

    /// <summary>
    /// Gets the translation to apply to every object of the block definition.
    /// </summary>
    public Vector3D DefinitionShift => CurrentBasePoint - NewBasePoint;

    /// <summary>
    /// Determines whether the relocation would change nothing.
    /// </summary>
    /// <param name="tolerance">The distance under which the two base points are considered equal.</param>
    /// <returns><see langword="true"/> when the new base point equals the current one.</returns>
    public bool IsNoOp(double tolerance) => NewBasePoint.IsEqualTo(CurrentBasePoint, tolerance);

    /// <summary>
    /// Gets the displacement to add to a reference's insertion point.
    /// </summary>
    /// <param name="referenceTransform">
    /// The reference's block-to-owner transform, captured <em>before</em> the
    /// definition is modified.
    /// </param>
    /// <returns>The insertion point offset, in the owner space's coordinates.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="referenceTransform"/> is <see langword="null"/>.</exception>
    public Vector3D GetInsertionOffset(Transform3D referenceTransform)
    {
        ArgumentNullException.ThrowIfNull(referenceTransform);

        return referenceTransform.TransformVector(NewBasePoint - CurrentBasePoint);
    }
}
