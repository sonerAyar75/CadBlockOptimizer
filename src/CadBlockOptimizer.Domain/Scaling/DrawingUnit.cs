namespace CadBlockOptimizer.Domain.Scaling;

/// <summary>
/// Units of a drawing or a block definition. The values match the AutoCAD
/// <c>INSUNITS</c> system variable, so they can be converted by casting.
/// </summary>
public enum DrawingUnit
{
    /// <summary>No unit; no scaling is applied on insertion.</summary>
    Unitless = 0,

    /// <summary>Inches.</summary>
    Inches = 1,

    /// <summary>Feet.</summary>
    Feet = 2,

    /// <summary>Miles.</summary>
    Miles = 3,

    /// <summary>Millimeters.</summary>
    Millimeters = 4,

    /// <summary>Centimeters.</summary>
    Centimeters = 5,

    /// <summary>Meters.</summary>
    Meters = 6,

    /// <summary>Kilometers.</summary>
    Kilometers = 7,

    /// <summary>Microinches.</summary>
    Microinches = 8,

    /// <summary>Mils (thousandths of an inch).</summary>
    Mils = 9,

    /// <summary>Yards.</summary>
    Yards = 10,

    /// <summary>Angstroms.</summary>
    Angstroms = 11,

    /// <summary>Nanometers.</summary>
    Nanometers = 12,

    /// <summary>Microns.</summary>
    Microns = 13,

    /// <summary>Decimeters.</summary>
    Decimeters = 14,

    /// <summary>Dekameters.</summary>
    Dekameters = 15,

    /// <summary>Hectometers.</summary>
    Hectometers = 16,

    /// <summary>Gigameters.</summary>
    Gigameters = 17,

    /// <summary>Astronomical units.</summary>
    AstronomicalUnits = 18,

    /// <summary>Light years.</summary>
    LightYears = 19,

    /// <summary>Parsecs.</summary>
    Parsecs = 20,

    /// <summary>US survey feet.</summary>
    USSurveyFeet = 21,

    /// <summary>US survey inches.</summary>
    USSurveyInches = 22,

    /// <summary>US survey yards.</summary>
    USSurveyYards = 23,

    /// <summary>US survey miles.</summary>
    USSurveyMiles = 24,
}
