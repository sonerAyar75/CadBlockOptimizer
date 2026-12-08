namespace CadBlockOptimizer.Domain.Scaling;

/// <summary>
/// Converts lengths between <see cref="DrawingUnit"/> values, the way AutoCAD
/// scales a block inserted into a drawing with other units.
/// </summary>
public static class UnitConversion
{
    private const double SurveyFoot = 1200.0 / 3937.0;

    private static readonly Dictionary<DrawingUnit, double> Meters = new()
    {
        [DrawingUnit.Inches] = 0.0254,
        [DrawingUnit.Feet] = 0.3048,
        [DrawingUnit.Miles] = 1609.344,
        [DrawingUnit.Millimeters] = 1e-3,
        [DrawingUnit.Centimeters] = 1e-2,
        [DrawingUnit.Meters] = 1,
        [DrawingUnit.Kilometers] = 1e3,
        [DrawingUnit.Microinches] = 0.0254e-6,
        [DrawingUnit.Mils] = 0.0254e-3,
        [DrawingUnit.Yards] = 0.9144,
        [DrawingUnit.Angstroms] = 1e-10,
        [DrawingUnit.Nanometers] = 1e-9,
        [DrawingUnit.Microns] = 1e-6,
        [DrawingUnit.Decimeters] = 1e-1,
        [DrawingUnit.Dekameters] = 1e1,
        [DrawingUnit.Hectometers] = 1e2,
        [DrawingUnit.Gigameters] = 1e9,
        [DrawingUnit.AstronomicalUnits] = 149_597_870_700,
        [DrawingUnit.LightYears] = 9_460_730_472_580_800,
        [DrawingUnit.Parsecs] = 3.085_677_581_491_367e16,
        [DrawingUnit.USSurveyFeet] = SurveyFoot,
        [DrawingUnit.USSurveyInches] = SurveyFoot / 12,
        [DrawingUnit.USSurveyYards] = SurveyFoot * 3,
        [DrawingUnit.USSurveyMiles] = SurveyFoot * 5280,
    };

    /// <summary>Gets the length of one unit in meters.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="meters">The length in meters; 0 for <see cref="DrawingUnit.Unitless"/>.</param>
    /// <returns><see langword="false"/> for <see cref="DrawingUnit.Unitless"/> and unknown values.</returns>
    public static bool TryGetMeters(DrawingUnit unit, out double meters) => Meters.TryGetValue(unit, out meters);

    /// <summary>
    /// Gets the factor AutoCAD applies when a block in <paramref name="from"/>
    /// units is inserted into a drawing in <paramref name="to"/> units.
    /// </summary>
    /// <param name="from">The block units.</param>
    /// <param name="to">The drawing units.</param>
    /// <returns>The factor; 1 when either unit is <see cref="DrawingUnit.Unitless"/>.</returns>
    public static double GetInsertionFactor(DrawingUnit from, DrawingUnit to) =>
        TryGetMeters(from, out double source) && TryGetMeters(to, out double target)
            ? source / target
            : 1;
}
