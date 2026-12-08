using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;
using CadBlockOptimizer.Domain.Geometry;

namespace CadBlockOptimizer.Application.Tests.BasePoints;

/// <summary>
/// An in-memory drawing implementing every port, with a real geometry model so
/// tests can check that the drawing looks the same after the use case runs.
/// </summary>
internal sealed class FakeDrawing : IBlockReader, IReferenceMover, IBlockContentShifter, IBlockContentFlattener, IUndoGrouping
{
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

    public CadObjectId AddReference(string id, BlockDefinitionInfo definition, Point3D position, Transform3D linear)
    {
        var referenceId = new CadObjectId(id);
        _references[referenceId] = new PlacedReference(definition.Id, position, linear);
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
        return new BlockReferenceInfo(referenceId, r.DefinitionId, Transform(r));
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

    public IDisposable Begin()
    {
        Log.Add("undo-begin");
        return new UndoEnd(Log);
    }

    private Transform3D Transform(PlacedReference r) =>
        Transform3D.CreateTranslation(r.Position - Point3D.Origin)
        * r.Linear
        * Transform3D.CreateTranslation(Point3D.Origin - _definitions[r.DefinitionId].BasePoint);

    private sealed record PlacedReference(CadObjectId DefinitionId, Point3D Position, Transform3D Linear);

    private sealed class UndoEnd(List<string> log) : IDisposable
    {
        public void Dispose() => log.Add("undo-end");
    }
}
