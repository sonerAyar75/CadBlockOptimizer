
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Blocks;

public static class BlockBasePointCalculator
{
    /// <summary>
    /// Local translation to apply to every entity of the block
    /// definition so that <paramref name="newBasePoint"/> lands on
    /// <paramref name="basePoint"/> (the definition origin).
    /// </summary>
    public static Vector3D CalculateDefinitionShift(
        Point3D basePoint,
        Point3D newBasePoint)
    {
        return basePoint - newBasePoint;
    }

    /// <summary>
    /// Offset to add to a reference's insertion point (in its owner
    /// space) so that the shifted geometry keeps its world position.
    /// </summary>
    public static Vector3D CalculatePositionOffset(
        Point3D oldBasePoint,
        Point3D newBasePoint,
        Transform3D referenceTransform)
    {
        ArgumentNullException.ThrowIfNull(referenceTransform);

        Vector3D basePointDelta = newBasePoint - oldBasePoint;

        return referenceTransform.TransformVector(basePointDelta);
    }
}

