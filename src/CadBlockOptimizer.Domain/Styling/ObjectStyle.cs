namespace CadBlockOptimizer.Domain.Styling;

/// <summary>
/// Display properties to apply to drawing objects: the contents of a block
/// definition or block references. Each property is optional;
/// <see langword="null"/> leaves it unchanged.
/// </summary>
/// <remarks>
/// The usual standard for reusable blocks is layer <c>0</c> with color,
/// linetype and lineweight <c>ByBlock</c>, so that every reference takes its
/// appearance from its own layer and properties. The same applies to block
/// references nested inside other blocks; see <see cref="NestedReferenceStandard"/>.
/// </remarks>
public sealed record ObjectStyle
{
    /// <summary>The name of the linetype that follows the layer.</summary>
    public const string LinetypeByLayer = "ByLayer";

    /// <summary>The name of the linetype that follows the block reference.</summary>
    public const string LinetypeByBlock = "ByBlock";

    /// <summary>The layer whose objects take the layer of the block reference.</summary>
    public const string LayerZero = "0";

    /// <summary>
    /// Gets the standard for block references nested inside other blocks:
    /// layer 0 and ByBlock color, linetype and lineweight, so they inherit
    /// everything from the reference of the parent block.
    /// </summary>
    public static ObjectStyle NestedReferenceStandard { get; } = new()
    {
        Layer = LayerZero,
        Color = EntityColor.ByBlock,
        Linetype = LinetypeByBlock,
        Lineweight = EntityLineweight.ByBlock,
    };

    /// <summary>Gets the color to apply, or <see langword="null"/>.</summary>
    public EntityColor? Color { get; init; }

    /// <summary>Gets the layer to put the objects on, or <see langword="null"/>.</summary>
    public string? Layer { get; init; }

    /// <summary>
    /// Gets the linetype to apply (<see cref="LinetypeByLayer"/>,
    /// <see cref="LinetypeByBlock"/> or a loaded linetype name), or <see langword="null"/>.
    /// </summary>
    public string? Linetype { get; init; }

    /// <summary>Gets the lineweight to apply, or <see langword="null"/>.</summary>
    public EntityLineweight? Lineweight { get; init; }

    /// <summary>Gets a value indicating whether no property is set.</summary>
    public bool IsEmpty =>
        Color is null
        && Lineweight is null
        && string.IsNullOrWhiteSpace(Layer)
        && string.IsNullOrWhiteSpace(Linetype);
}
