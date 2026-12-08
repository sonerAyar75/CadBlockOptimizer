using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Domain.Scaling;

namespace CadBlockOptimizer.Domain.Tests.Scaling;

public class ReferenceScaleTests
{
    [Fact]
    public void Analyze_WithoutReferences_ReportsNoReferences()
    {
        Assert.Equal(ReferenceScaleState.NoReferences, ReferenceScale.Analyze([]).State);
    }

    [Fact]
    public void Analyze_WithUnitScale_IsUnscaledEvenWhenRotated()
    {
        ReferenceScale scale = ReferenceScale.Analyze([Transform3D.Identity, Transform3D.CreateRotationZ(1.2)]);

        Assert.Equal(ReferenceScaleState.Unscaled, scale.State);
        Assert.False(scale.CanNormalize);
    }

    [Fact]
    public void Analyze_WithCommonUniformScale_FindsTheFactor()
    {
        ReferenceScale scale = ReferenceScale.Analyze(
        [
            Transform3D.CreateScale(25.4, 25.4, 25.4),
            Transform3D.CreateTranslation(5, 6, 0) * Transform3D.CreateRotationZ(0.7) * Transform3D.CreateScale(25.4, 25.4, 25.4),
        ]);

        Assert.Equal(ReferenceScaleState.Uniform, scale.State);
        Assert.Equal(25.4, scale.Factor, 9);
        Assert.True(scale.CanNormalize);
    }

    [Fact]
    public void Analyze_WithDifferentFactors_IsMixed()
    {
        ReferenceScale scale = ReferenceScale.Analyze([Transform3D.CreateScale(2, 2, 2), Transform3D.CreateScale(3, 3, 3)]);

        Assert.Equal(ReferenceScaleState.Mixed, scale.State);
    }

    [Fact]
    public void Analyze_WithNonUniformScale_IsNonUniform()
    {
        ReferenceScale scale = ReferenceScale.Analyze([Transform3D.CreateScale(2, 2, 2), Transform3D.CreateScale(2, 2, 1)]);

        Assert.Equal(ReferenceScaleState.NonUniform, scale.State);
    }

    [Fact]
    public void Analyze_WithMirroredReference_IsMirrored()
    {
        ReferenceScale scale = ReferenceScale.Analyze([Transform3D.CreateScale(-2, 2, 2)]);

        Assert.Equal(ReferenceScaleState.Mirrored, scale.State);
    }
}
