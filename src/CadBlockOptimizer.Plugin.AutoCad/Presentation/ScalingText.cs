using System.Globalization;
using System.Text.RegularExpressions;
using CadBlockOptimizer.Domain.Scaling;

namespace CadBlockOptimizer.Plugin.AutoCad.Presentation;

/// <summary>User-facing wording for units and reference scale, shared by the dialog and the command line.</summary>
internal static partial class ScalingText
{
    /// <summary>Gets the display name of a unit, for example "US Survey Feet".</summary>
    /// <param name="unit">The unit.</param>
    /// <returns>The display name.</returns>
    public static string UnitName(DrawingUnit unit) => unit switch
    {
        DrawingUnit.USSurveyFeet => "US Survey Feet",
        DrawingUnit.USSurveyInches => "US Survey Inches",
        DrawingUnit.USSurveyYards => "US Survey Yards",
        DrawingUnit.USSurveyMiles => "US Survey Miles",
        _ => WordBoundary().Replace(unit.ToString(), " "),
    };

    /// <summary>Formats a scale factor compactly, for example 1000 or 0.0254.</summary>
    /// <param name="factor">The factor.</param>
    /// <returns>The text.</returns>
    public static string Factor(double factor) => factor.ToString("0.######", CultureInfo.InvariantCulture);

    /// <summary>Explains how a block in the given units is scaled when inserted into the drawing.</summary>
    /// <param name="blockUnits">The block units.</param>
    /// <param name="drawingUnits">The drawing units.</param>
    /// <returns>The explanation.</returns>
    public static string Insertion(DrawingUnit blockUnits, DrawingUnit drawingUnits)
    {
        string drawing = $"Drawing units: {UnitName(drawingUnits)}.";

        if (blockUnits == DrawingUnit.Unitless || drawingUnits == DrawingUnit.Unitless)
        {
            return $"{drawing} The block is inserted without unit scaling.";
        }

        double factor = UnitConversion.GetInsertionFactor(blockUnits, drawingUnits);

        return Math.Abs(factor - 1) < 1e-12
            ? $"{drawing} The block is inserted at its own size."
            : $"{drawing} New insertions are scaled by {Factor(factor)}.";
    }

    /// <summary>Explains the reference scale and whether it can be normalized.</summary>
    /// <param name="scale">The analysis.</param>
    /// <param name="isDynamic">Whether the block is a dynamic block.</param>
    /// <returns>The explanation.</returns>
    public static string ReferenceScale(ReferenceScale scale, bool isDynamic)
    {
        ArgumentNullException.ThrowIfNull(scale);

        if (isDynamic && scale.State != ReferenceScaleState.Unscaled)
        {
            return "Not available for dynamic blocks.";
        }

        return scale.State switch
        {
            ReferenceScaleState.NoReferences => "The block has no references.",
            ReferenceScaleState.Unscaled => "All references have scale 1.",
            ReferenceScaleState.Uniform =>
                $"All references are scaled by {Factor(scale.Factor)}. The contents are scaled by {Factor(scale.Factor)} and every reference is set to scale 1; the drawing looks the same.",
            ReferenceScaleState.NonUniform => "Not available: some references have different X, Y and Z scale factors.",
            ReferenceScaleState.Mirrored => "Not available: some references are mirrored.",
            ReferenceScaleState.Mixed => "Not available: the references have different scale factors.",
            _ => string.Empty,
        };
    }

    [GeneratedRegex("(?<=[a-z])(?=[A-Z])")]
    private static partial Regex WordBoundary();
}
