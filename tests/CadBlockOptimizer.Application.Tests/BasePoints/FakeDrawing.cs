using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Domain.Scaling;
using CadBlockOptimizer.Domain.Styling;

namespace CadBlockOptimizer.Application.Tests.BasePoints;

/// <summary>
/// An in-memory drawing implementing every port, with a real geometry model so
/// tests can check that the drawing looks the same after the use case runs.
/// </summary>
internal sealed class FakeDrawing :
    IBlockReader,
    IReferenceMover,
    IBlockContentShifter,
    IBlockContentFlattener,
    IBlockContentStyler,
    IReferenceStyler,
    IBlockScaleNormalizer,
    IBlockSettingsStore,
    IBlockOverlapCleaner,
    IUndoGrouping
{
    private int _undoDepth;

    private readonly Dictionary<CadObjectId, BlockDefinitionInfo> _definitions = [];
    private readonly Dictionary<CadObjectId, List<Point3D>> _contents = [];
    private readonly Dictionary<CadObjectId, PlacedReference> _references = [];

    public List<string> Log { get; } = [];

    public bool ShifterAcceptsDynamic { get; set; } = true;

    public BlockDefinitionInfo AddDefinition(string id, string name, Point3D basePoint, BlockTraits traits, params Point3D[] contents)
    {
        var definition = new BlockDefinitionInfo(new CadObjectId(id), name, basePoint, traits);
        _definitions[definition.Id] = definition;
        _contents[definition.Id] = [.. contents];
        return definition;
    }

    public CadObjectId AddReference(string id, BlockDefinitionInfo definition, Point3D position, Transform3D linear, bool isNested = false)
    {
        var referenceId = new CadObjectId(id);
        _references[referenceId] = new PlacedReference(definition.Id, position, linear, isNested);
        return referenceId;
    }

    /// <summary>Where every content point of every reference is displayed.</summary>
    public List<Point3D> WorldPoints() => _references.Values
        .SelectMany(r => _contents[r.DefinitionId].Select(p => Transform(r).TransformPoint(p)))
        .ToList();

    public Point3D PositionOf(CadObjectId referenceId) => _references[referenceId].Position;

    public BlockReferenceInfo GetReference(CadObjectId referenceId)
    {
        PlacedReference r = _references[referenceId];
        return new BlockReferenceInfo(referenceId, r.DefinitionId, Transform(r), r.IsNested);
    }

    public BlockDefinitionInfo GetDefinition(CadObjectId definitionId) => _definitions[definitionId];

    public IReadOnlyList<BlockReferenceInfo> GetReferences(BlockDefinitionInfo definition) => _references
        .Where(pair => pair.Value.DefinitionId == definition.Id)
        .Select(pair => GetReference(pair.Key))
        .ToList();

    public void MoveInsertionPoints(IReadOnlyCollection<InsertionPointMove> moves)
    {
        Log.Add("move");

        foreach (InsertionPointMove move in moves)
        {
            PlacedReference r = _references[move.ReferenceId];
            _references[move.ReferenceId] = r with { Position = r.Position + move.Offset };
        }
    }

    public bool CanShift(BlockDefinitionInfo definition) => ShifterAcceptsDynamic || !definition.IsDynamic;

    public void Shift(BlockDefinitionInfo definition, Vector3D offset)
    {
        Log.Add("shift");
        _contents[definition.Id] = _contents[definition.Id].Select(p => p + offset).ToList();
    }

    /// <summary>Content points of a definition, in block coordinates.</summary>
    public IReadOnlyList<Point3D> ContentsOf(BlockDefinitionInfo definition) => _contents[definition.Id];

    public FlattenResult Flatten(BlockDefinitionInfo definition, double elevation)
    {
        Log.Add(FormattableString.Invariant($"flatten:{elevation}"));

        List<Point3D> points = _contents[definition.Id];
        int alreadyFlat = points.Count(p => p.Z == elevation);
        _contents[definition.Id] = points.Select(p => p.WithZ(elevation)).ToList();

        return new FlattenResult(points.Count - alreadyFlat, alreadyFlat, 0);
    }

    /// <summary>Applied content styles, per definition.</summary>
    public Dictionary<CadObjectId, ObjectStyle> Styles { get; } = [];

    /// <summary>Style applied to each reference.</summary>
    public Dictionary<CadObjectId, ObjectStyle> ReferenceStyles { get; } = [];

    public int Apply(BlockDefinitionInfo definition, ObjectStyle style)
    {
        Log.Add("style");
        Styles[definition.Id] = style;
        return _contents[definition.Id].Count;
    }

    public int Apply(IReadOnlyCollection<CadObjectId> referenceIds, ObjectStyle style)
    {
        Log.Add($"refstyle:{style.Layer}:{referenceIds.Count}");

        foreach (CadObjectId id in referenceIds)
        {
            ReferenceStyles[id] = style;
        }

        return referenceIds.Count;
    }

    /// <summary>Gets or sets the drawing units.</summary>
    public DrawingUnit DrawingUnits { get; set; } = DrawingUnit.Millimeters;

    /// <summary>Definition settings, per definition.</summary>
    public Dictionary<CadObjectId, BlockDefinitionSettings> Settings { get; } = [];

    public DrawingUnit GetDrawingUnits() => DrawingUnits;

    public BlockDefinitionSettings GetSettings(BlockDefinitionInfo definition) =>
        Settings.TryGetValue(definition.Id, out BlockDefinitionSettings? settings)
            ? settings
            : new BlockDefinitionSettings(DrawingUnit.Unitless, BlockScaling.Any, Explodable: true);

    public void SetSettings(BlockDefinitionInfo definition, BlockDefinitionSettings settings)
    {
        Log.Add($"settings:{settings.Units}");
        Settings[definition.Id] = settings;
    }

    public int Normalize(BlockDefinitionInfo definition, double factor, IReadOnlyCollection<CadObjectId> referenceIds)
    {
        Log.Add(FormattableString.Invariant($"rescale:{factor}"));

        Point3D basePoint = definition.BasePoint;
        _contents[definition.Id] = _contents[definition.Id].Select(p => basePoint + ((p - basePoint) * factor)).ToList();

        foreach (CadObjectId id in referenceIds)
        {
            PlacedReference r = _references[id];
            _references[id] = r with { Linear = r.Linear * Transform3D.CreateScale(1 / factor, 1 / factor, 1 / factor) };
        }

        return referenceIds.Count;
    }

    public OverlapCleanupResult Clean(BlockDefinitionInfo definition, double tolerance)
    {
        Log.Add(FormattableString.Invariant($"overlaps:{tolerance}"));
        return new OverlapCleanupResult(2, 1);
    }

    /// <summary>Models the nesting contract: only the outermost group is logged.</summary>
    public IDisposable Begin()
    {
        if (_undoDepth++ == 0)
        {
            Log.Add("undo-begin");
        }

        return new UndoEnd(this);
    }

    private Transform3D Transform(PlacedReference r) =>
        Transform3D.CreateTranslation(r.Position - Point3D.Origin)
        * r.Linear
        * Transform3D.CreateTranslation(Point3D.Origin - _definitions[r.DefinitionId].BasePoint);

    private sealed record PlacedReference(CadObjectId DefinitionId, Point3D Position, Transform3D Linear, bool IsNested);

    private sealed class UndoEnd(FakeDrawing drawing) : IDisposable
    {
        public void Dispose()
        {
            if (--drawing._undoDepth == 0)
            {
                drawing.Log.Add("undo-end");
            }
        }
    }
}
