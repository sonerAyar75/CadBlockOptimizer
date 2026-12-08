using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Domain.Scaling;

/// <summary>
/// The common scale of the references of a block, which decides whether the
/// scale can be moved into the block definition without changing the drawing.
/// </summary>
/// <remarks>
/// When every reference is scaled by the same factor <c>s</c>, scaling the
/// contents by <c>s</c> about the base point and setting every reference
/// scale to 1 leaves every displayed point where it was:
/// <c>P + R·(s·(p − B))</c> before and after.
/// </remarks>
public sealed record ReferenceScale
{
    private const double RelativeTolerance = 1e-9;

    private ReferenceScale(ReferenceScaleState state, double factor)
    {
        State = state;
        Factor = factor;
    }

    /// <summary>Gets what the references have in common.</summary>
    public ReferenceScaleState State { get; }

    /// <summary>Gets the common scale factor; meaningful for <see cref="ReferenceScaleState.Uniform"/> only, 1 otherwise.</summary>
    public double Factor { get; }

    /// <summary>Gets a value indicating whether the scale can be moved into the definition.</summary>
    public bool CanNormalize => State == ReferenceScaleState.Uniform;

    /// <summary>Analyzes the transforms of all references of a block.</summary>
    /// <param name="transforms">The block-to-owner transform of every reference.</param>
    /// <returns>The analysis.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="transforms"/> is <see langword="null"/>.</exception>
    public static ReferenceScale Analyze(IEnumerable<Transform3D> transforms)
    {
        ArgumentNullException.ThrowIfNull(transforms);

        double? common = null;
        bool mixed = false;

        foreach (Transform3D transform in transforms)
        {
            double x = transform.TransformVector(new Vector3D(1, 0, 0)).Length;
            double y = transform.TransformVector(new Vector3D(0, 1, 0)).Length;
            double z = transform.TransformVector(new Vector3D(0, 0, 1)).Length;

            if (!AreEqual(x, y) || !AreEqual(x, z))
            {
                return new ReferenceScale(ReferenceScaleState.NonUniform, 1);
            }

            if (Determinant(transform) < 0)
            {
                return new ReferenceScale(ReferenceScaleState.Mirrored, 1);
            }

            if (common is null)
            {
                common = x;
            }
            else if (!AreEqual(common.Value, x))
            {
                mixed = true;
            }
        }

        return common switch
        {
            null => new ReferenceScale(ReferenceScaleState.NoReferences, 1),
            _ when mixed => new ReferenceScale(ReferenceScaleState.Mixed, 1),
            { } s when AreEqual(s, 1) => new ReferenceScale(ReferenceScaleState.Unscaled, 1),
            { } s => new ReferenceScale(ReferenceScaleState.Uniform, s),
        };
    }

    private static bool AreEqual(double a, double b) =>
        Math.Abs(a - b) <= RelativeTolerance * Math.Max(Math.Abs(a), Math.Abs(b));

    private static double Determinant(Transform3D transform)
    {
        Vector3D a = transform.TransformVector(new Vector3D(1, 0, 0));
        Vector3D b = transform.TransformVector(new Vector3D(0, 1, 0));
        Vector3D c = transform.TransformVector(new Vector3D(0, 0, 1));

        return a.X * ((b.Y * c.Z) - (b.Z * c.Y))
            - a.Y * ((b.X * c.Z) - (b.Z * c.X))
            + a.Z * ((b.X * c.Y) - (b.Y * c.X));
    }
}
