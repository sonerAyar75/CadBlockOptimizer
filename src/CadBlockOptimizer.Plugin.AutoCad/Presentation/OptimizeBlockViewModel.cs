using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using CadBlockOptimizer.Application.Modifications;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Domain.Scaling;
using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Plugin.AutoCad.Presentation;

/// <summary>A color entry of the color list in the Optimize Block dialog.</summary>
/// <param name="Label">The text shown in the list.</param>
/// <param name="Color">The color.</param>
public sealed record ColorOption(string Label, EntityColor Color)
{
    /// <summary>Returns <see cref="Label"/>, which the list displays.</summary>
    /// <returns>The label.</returns>
    public override string ToString() => Label;
}

/// <summary>A unit entry of the block unit list in the Optimize Block dialog.</summary>
/// <param name="Label">The text shown in the list.</param>
/// <param name="Unit">The unit.</param>
public sealed record UnitOption(string Label, DrawingUnit Unit)
{
    /// <summary>Returns <see cref="Label"/>, which the list displays.</summary>
    /// <returns>The label.</returns>
    public override string ToString() => Label;
}

/// <summary>
/// State and logic of the Optimize Block dialog. It knows nothing about
/// AutoCAD; the window and the command translate to and from it.
/// </summary>
public sealed class OptimizeBlockViewModel : INotifyPropertyChanged
{
    private static readonly (short Index, string Name)[] StandardColors =
    [
        (1, "Red"), (2, "Yellow"), (3, "Green"), (4, "Cyan"), (5, "Blue"), (6, "Magenta"), (7, "White"),
    ];

    private bool _changeBasePoint;
    private bool _zeroBasePointZ;
    private bool _flattenContents;
    private bool _applyColor;
    private ColorOption _selectedColor;
    private bool _applyContentLayer;
    private string _contentLayer;
    private bool _applyLinetype;
    private string _linetype;
    private bool _applyLineweight;
    private EntityLineweight _lineweight;
    private bool _applyReferenceLayer;
    private string _referenceLayer;
    private bool _normalizeNestedReferences;
    private readonly BlockDefinitionSettings _currentSettings;
    private readonly DrawingUnit _drawingUnits;
    private UnitOption _blockUnit;
    private bool _scaleUniformly;
    private bool _allowExploding;
    private bool _normalizeReferenceScale;
    private bool _removeOverlaps;
    private string _overlapTolerance;

    /// <summary>Initializes the view model.</summary>
    /// <param name="summary">The selected block.</param>
    /// <param name="layers">The layer names of the drawing.</param>
    /// <param name="linetypes">The loaded linetype names.</param>
    /// <param name="settings">The choices of the previous run.</param>
    /// <param name="selectedReferenceLayer">The layer of the selected reference, used when no reference layer was chosen before.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public OptimizeBlockViewModel(
        BlockSummary summary,
        IReadOnlyList<string> layers,
        IReadOnlyList<string> linetypes,
        OptimizeBlockSettings settings,
        string selectedReferenceLayer)
    {
        ArgumentNullException.ThrowIfNull(summary);
        ArgumentNullException.ThrowIfNull(layers);
        ArgumentNullException.ThrowIfNull(linetypes);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(selectedReferenceLayer);

        BlockName = summary.Name;
        BlockDescription = string.Format(
            CultureInfo.InvariantCulture,
            "{0}, {1} reference(s), {2} nested in other blocks",
            summary.IsDynamic ? "Dynamic block" : "Block",
            summary.ReferenceCount,
            summary.NestedReferenceCount);
        CanChangeBasePoint = summary.CanChangeBasePoint;
        HasNestedReferences = summary.NestedReferenceCount > 0;
        Layers = layers;
        Linetypes = linetypes;
        Lineweights =
        [
            EntityLineweight.ByLayer,
            EntityLineweight.ByBlock,
            EntityLineweight.Default,
            .. EntityLineweight.StandardWeights.Select(EntityLineweight.FromHundredthsOfMillimeter),
        ];

        Colors =
        [
            new ColorOption("ByLayer", EntityColor.ByLayer),
            new ColorOption("ByBlock", EntityColor.ByBlock),
            .. StandardColors.Select(c => new ColorOption(c.Name, EntityColor.FromIndex(c.Index))),
        ];

        _changeBasePoint = settings.ChangeBasePoint && CanChangeBasePoint;
        _zeroBasePointZ = settings.ZeroBasePointZ;
        _flattenContents = settings.FlattenContents;
        _applyColor = settings.ApplyColor;
        _selectedColor = FindOrAddColor(settings.Color);
        _applyContentLayer = settings.ApplyContentLayer;
        _contentLayer = settings.ContentLayer;
        _applyLinetype = settings.ApplyLinetype;
        _linetype = linetypes.Contains(settings.Linetype, StringComparer.OrdinalIgnoreCase)
            ? settings.Linetype
            : ObjectStyle.LinetypeByBlock;
        _applyLineweight = settings.ApplyLineweight;
        _lineweight = settings.Lineweight;
        _applyReferenceLayer = settings.ApplyReferenceLayer;
        _referenceLayer = string.IsNullOrWhiteSpace(settings.ReferenceLayer) ? selectedReferenceLayer : settings.ReferenceLayer;
        _normalizeNestedReferences = settings.NormalizeNestedReferences && HasNestedReferences;

        _currentSettings = summary.Settings;
        _drawingUnits = summary.DrawingUnits;
        Units = Enum.GetValues<DrawingUnit>().Select(u => new UnitOption(ScalingText.UnitName(u), u)).ToList();
        _blockUnit = Units.FirstOrDefault(u => u.Unit == summary.Settings.Units) ?? Units[0];
        _scaleUniformly = summary.Settings.Scaling == BlockScaling.Uniform;
        _allowExploding = summary.Settings.Explodable;
        CanNormalizeReferenceScale = summary.CanNormalizeReferenceScale;
        ReferenceScaleDescription = ScalingText.ReferenceScale(summary.ReferenceScale, summary.IsDynamic);
        CanRemoveOverlaps = summary.CanRemoveOverlaps;
        _removeOverlaps = settings.RemoveOverlaps && CanRemoveOverlaps;
        _overlapTolerance = settings.OverlapTolerance;
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets the block name.</summary>
    public string BlockName { get; }

    /// <summary>Gets a one-line description of the block.</summary>
    public string BlockDescription { get; }

    /// <summary>Gets a value indicating whether the base point can be changed.</summary>
    public bool CanChangeBasePoint { get; }

    /// <summary>Gets a value indicating whether the Base Point parameter note is shown.</summary>
    public bool ShowBasePointParameterNote => !CanChangeBasePoint;

    /// <summary>Gets a value indicating whether the block is nested inside other blocks.</summary>
    public bool HasNestedReferences { get; }

    /// <summary>Gets the layer names of the drawing.</summary>
    public IReadOnlyList<string> Layers { get; }

    /// <summary>Gets the loaded linetype names.</summary>
    public IReadOnlyList<string> Linetypes { get; }

    /// <summary>Gets the lineweights offered in the lineweight list.</summary>
    public IReadOnlyList<EntityLineweight> Lineweights { get; }

    /// <summary>Gets the colors offered in the color list.</summary>
    public ObservableCollection<ColorOption> Colors { get; }

    /// <summary>Gets or sets a value indicating whether a new base point is specified after the dialog closes.</summary>
    public bool ChangeBasePoint
    {
        get => _changeBasePoint;
        set => Set(ref _changeBasePoint, value && CanChangeBasePoint);
    }

    /// <summary>Gets or sets a value indicating whether the Z of the new base point is set to 0.</summary>
    public bool ZeroBasePointZ
    {
        get => _zeroBasePointZ;
        set => Set(ref _zeroBasePointZ, value);
    }

    /// <summary>Gets or sets a value indicating whether the contents are flattened.</summary>
    public bool FlattenContents
    {
        get => _flattenContents;
        set => Set(ref _flattenContents, value);
    }

    /// <summary>Gets or sets a value indicating whether the content color is changed.</summary>
    public bool ApplyColor
    {
        get => _applyColor;
        set => Set(ref _applyColor, value);
    }

    /// <summary>Gets or sets the content color.</summary>
    public ColorOption SelectedColor
    {
        get => _selectedColor;
        set => Set(ref _selectedColor, value ?? _selectedColor);
    }

    /// <summary>Gets or sets a value indicating whether the content layer is changed.</summary>
    public bool ApplyContentLayer
    {
        get => _applyContentLayer;
        set => Set(ref _applyContentLayer, value);
    }

    /// <summary>Gets or sets the content layer.</summary>
    public string ContentLayer
    {
        get => _contentLayer;
        set => Set(ref _contentLayer, value ?? string.Empty);
    }

    /// <summary>Gets or sets a value indicating whether the content linetype is changed.</summary>
    public bool ApplyLinetype
    {
        get => _applyLinetype;
        set => Set(ref _applyLinetype, value);
    }

    /// <summary>Gets or sets the content linetype.</summary>
    public string Linetype
    {
        get => _linetype;
        set => Set(ref _linetype, value ?? ObjectStyle.LinetypeByBlock);
    }

    /// <summary>Gets or sets a value indicating whether the content lineweight is changed.</summary>
    public bool ApplyLineweight
    {
        get => _applyLineweight;
        set => Set(ref _applyLineweight, value);
    }

    /// <summary>Gets or sets the content lineweight.</summary>
    public EntityLineweight Lineweight
    {
        get => _lineweight;
        set => Set(ref _lineweight, value ?? EntityLineweight.ByBlock);
    }

    /// <summary>Gets or sets a value indicating whether the references in model space and layouts are moved to another layer.</summary>
    public bool ApplyReferenceLayer
    {
        get => _applyReferenceLayer;
        set => Set(ref _applyReferenceLayer, value);
    }

    /// <summary>Gets or sets the layer for the references in model space and layouts.</summary>
    public string ReferenceLayer
    {
        get => _referenceLayer;
        set => Set(ref _referenceLayer, value ?? string.Empty);
    }

    /// <summary>Gets or sets a value indicating whether nested references are set to layer 0 and ByBlock.</summary>
    public bool NormalizeNestedReferences
    {
        get => _normalizeNestedReferences;
        set => Set(ref _normalizeNestedReferences, value && HasNestedReferences);
    }

    /// <summary>Gets a value indicating whether duplicate and overlapping objects can be removed (static blocks only).</summary>
    public bool CanRemoveOverlaps { get; }

    /// <summary>Gets a value indicating whether the note about dynamic blocks is shown under the overlap option.</summary>
    public bool ShowOverlapDynamicNote => !CanRemoveOverlaps;

    /// <summary>Gets or sets a value indicating whether duplicate and overlapping objects are removed.</summary>
    public bool RemoveOverlaps
    {
        get => _removeOverlaps;
        set => Set(ref _removeOverlaps, value && CanRemoveOverlaps);
    }

    /// <summary>Gets or sets the overlap tolerance as typed.</summary>
    public string OverlapTolerance
    {
        get => _overlapTolerance;
        set => Set(ref _overlapTolerance, value ?? string.Empty);
    }

    /// <summary>Parses <see cref="OverlapTolerance"/>; a period or the current culture's decimal separator is accepted.</summary>
    /// <param name="tolerance">The tolerance, when valid.</param>
    /// <returns><see langword="true"/> for a positive number.</returns>
    public bool TryGetOverlapTolerance(out double tolerance) =>
        (double.TryParse(OverlapTolerance, NumberStyles.Float, CultureInfo.InvariantCulture, out tolerance)
            || double.TryParse(OverlapTolerance, NumberStyles.Float, CultureInfo.CurrentCulture, out tolerance))
        && tolerance > 0
        && double.IsFinite(tolerance);

    /// <summary>Gets the units offered in the block unit list.</summary>
    public IReadOnlyList<UnitOption> Units { get; }

    /// <summary>Gets or sets the block unit.</summary>
    public UnitOption BlockUnit
    {
        get => _blockUnit;
        set
        {
            Set(ref _blockUnit, value ?? _blockUnit);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InsertionDescription)));
        }
    }

    /// <summary>Gets an explanation of how new insertions of the block are scaled.</summary>
    public string InsertionDescription => ScalingText.Insertion(BlockUnit.Unit, _drawingUnits);

    /// <summary>Gets or sets a value indicating whether the references are scaled uniformly.</summary>
    public bool ScaleUniformly
    {
        get => _scaleUniformly;
        set => Set(ref _scaleUniformly, value);
    }

    /// <summary>Gets or sets a value indicating whether the references can be exploded.</summary>
    public bool AllowExploding
    {
        get => _allowExploding;
        set => Set(ref _allowExploding, value);
    }

    /// <summary>Gets a value indicating whether the reference scale can be moved into the definition.</summary>
    public bool CanNormalizeReferenceScale { get; }

    /// <summary>Gets an explanation of the current reference scale.</summary>
    public string ReferenceScaleDescription { get; }

    /// <summary>Gets or sets a value indicating whether the reference scale is moved into the definition.</summary>
    public bool NormalizeReferenceScale
    {
        get => _normalizeReferenceScale;
        set => Set(ref _normalizeReferenceScale, value && CanNormalizeReferenceScale);
    }

    /// <summary>Gets the definition settings as currently chosen.</summary>
    public BlockDefinitionSettings DefinitionSettings => new(
        BlockUnit.Unit,
        ScaleUniformly ? BlockScaling.Uniform : BlockScaling.Any,
        AllowExploding);

    /// <summary>Gets a value indicating whether the definition settings differ from the block's current ones.</summary>
    public bool HasDefinitionSettingsChanges => DefinitionSettings != _currentSettings;

    /// <summary>Gets a value indicating whether at least one change is selected.</summary>
    public bool HasChanges =>
        ChangeBasePoint
        || FlattenContents
        || ApplyColor
        || (ApplyContentLayer && !string.IsNullOrWhiteSpace(ContentLayer))
        || ApplyLinetype
        || ApplyLineweight
        || (ApplyReferenceLayer && !string.IsNullOrWhiteSpace(ReferenceLayer))
        || NormalizeNestedReferences
        || HasDefinitionSettingsChanges
        || NormalizeReferenceScale
        || RemoveOverlaps;

    /// <summary>Gets the layer names the user typed that must be validated before applying.</summary>
    public IEnumerable<string> LayerNamesToValidate
    {
        get
        {
            if (ApplyContentLayer && !string.IsNullOrWhiteSpace(ContentLayer))
            {
                yield return ContentLayer.Trim();
            }

            if (ApplyReferenceLayer && !string.IsNullOrWhiteSpace(ReferenceLayer))
            {
                yield return ReferenceLayer.Trim();
            }
        }
    }

    /// <summary>Selects a color picked in the AutoCAD Select Color dialog, adding it to the list if needed.</summary>
    /// <param name="color">The picked color.</param>
    public void UseColor(EntityColor color)
    {
        SelectedColor = FindOrAddColor(color);
        ApplyColor = true;
    }

    /// <summary>Builds the use case request from the current choices.</summary>
    /// <param name="referenceId">The selected reference.</param>
    /// <param name="newBasePoint">The picked base point, when <see cref="ChangeBasePoint"/> is set.</param>
    /// <returns>The request.</returns>
    public ModifyBlockRequest ToRequest(CadObjectId referenceId, Point3D? newBasePoint)
    {
        var style = new ObjectStyle
        {
            Color = ApplyColor ? SelectedColor.Color : null,
            Layer = ApplyContentLayer ? ContentLayer.Trim() : null,
            Linetype = ApplyLinetype ? Linetype : null,
            Lineweight = ApplyLineweight ? Lineweight : null,
        };

        return new ModifyBlockRequest(referenceId)
        {
            NewBasePoint = ChangeBasePoint ? newBasePoint : null,
            ZeroBasePointZ = ZeroBasePointZ,
            FlattenContents = FlattenContents,
            ContentStyle = style.IsEmpty ? null : style,
            ReferenceLayer = ApplyReferenceLayer ? ReferenceLayer.Trim() : null,
            NormalizeNestedReferences = NormalizeNestedReferences,
            DefinitionSettings = HasDefinitionSettingsChanges ? DefinitionSettings : null,
            NormalizeReferenceScale = NormalizeReferenceScale,
            OverlapTolerance = RemoveOverlaps && TryGetOverlapTolerance(out double tolerance) ? tolerance : null,
        };
    }

    /// <summary>Captures the current choices so the next run starts from them.</summary>
    /// <param name="previous">The settings this dialog started from, kept for options that were unavailable.</param>
    /// <returns>The settings.</returns>
    public OptimizeBlockSettings ToSettings(OptimizeBlockSettings previous)
    {
        ArgumentNullException.ThrowIfNull(previous);

        return new OptimizeBlockSettings
        {
            ChangeBasePoint = CanChangeBasePoint ? ChangeBasePoint : previous.ChangeBasePoint,
            ZeroBasePointZ = ZeroBasePointZ,
            FlattenContents = FlattenContents,
            ApplyColor = ApplyColor,
            Color = SelectedColor.Color,
            ApplyContentLayer = ApplyContentLayer,
            ContentLayer = ContentLayer,
            ApplyLinetype = ApplyLinetype,
            Linetype = Linetype,
            ApplyLineweight = ApplyLineweight,
            Lineweight = Lineweight,
            ApplyReferenceLayer = ApplyReferenceLayer,
            ReferenceLayer = ReferenceLayer,
            NormalizeNestedReferences = HasNestedReferences ? NormalizeNestedReferences : previous.NormalizeNestedReferences,
            RemoveOverlaps = CanRemoveOverlaps ? RemoveOverlaps : previous.RemoveOverlaps,
            OverlapTolerance = OverlapTolerance,
        };
    }

    private ColorOption FindOrAddColor(EntityColor color)
    {
        ColorOption? existing = Colors.FirstOrDefault(option => option.Color == color);

        if (existing is not null)
        {
            return existing;
        }

        string label = color.Kind == ColorKind.Indexed ? $"Color {color}" : color.ToString();
        var added = new ColorOption(label, color);
        Colors.Add(added);
        return added;
    }

    private void Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasChanges)));
    }
}
