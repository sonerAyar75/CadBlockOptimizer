using CadBlockOptimizer.Domain.Geometry;
using CadBlockOptimizer.Domain.Overlaps;

namespace CadBlockOptimizer.Domain.Tests.Overlaps;

public class CollinearLineMergerTests
{
    private const double Tolerance = 1e-6;

    private static LineItem Line(int index, double x1, double y1, double x2, double y2, string key = "A") =>
        new(index, new Point3D(x1, y1, 0), new Point3D(x2, y2, 0), key);

    [Fact]
    public void Merge_PartlyOverlappingLines_BecomeOneLine()
    {
        IReadOnlyList<MergedLine> merged = CollinearLineMerger.Merge([Line(0, 0, 0, 10, 0), Line(1, 5, 0, 15, 0)], Tolerance);

        MergedLine group = Assert.Single(merged);
        Assert.Equal(0, group.KeptIndex);
        Assert.Equal(new Point3D(0, 0, 0), group.Start);
        Assert.Equal(new Point3D(15, 0, 0), group.End);
        Assert.Equal([1], group.RemovedIndices);
    }

    [Fact]
    public void Merge_ReversedDuplicateAndContainedLine_AreRemoved()
    {
        IReadOnlyList<MergedLine> merged = CollinearLineMerger.Merge(
            [Line(0, 0, 0, 10, 10), Line(1, 10, 10, 0, 0), Line(2, 2, 2, 4, 4)],
            Tolerance);

        MergedLine group = Assert.Single(merged);
        Assert.Equal(0, group.KeptIndex);
        Assert.Equal([1, 2], group.RemovedIndices);
        Assert.Equal(new Point3D(0, 0, 0), group.Start);
        Assert.Equal(new Point3D(10, 10, 0), group.End);
    }

    [Fact]
    public void Merge_KeepsTheDirectionOfTheKeptLine()
    {
        MergedLine group = Assert.Single(CollinearLineMerger.Merge([Line(0, 10, 0, 0, 0), Line(1, 5, 0, 20, 0)], Tolerance));

        Assert.Equal(new Point3D(20, 0, 0), group.Start);
        Assert.Equal(new Point3D(0, 0, 0), group.End);
    }

    [Fact]
    public void Merge_LeavesLinesThatOnlyTouchOrAreParallel()
    {
        Assert.Empty(CollinearLineMerger.Merge([Line(0, 0, 0, 10, 0), Line(1, 10, 0, 20, 0)], Tolerance));
        Assert.Empty(CollinearLineMerger.Merge([Line(0, 0, 0, 10, 0), Line(1, 0, 1, 10, 1)], Tolerance));
    }

    [Fact]
    public void Merge_LeavesLinesWithDifferentProperties()
    {
        Assert.Empty(CollinearLineMerger.Merge([Line(0, 0, 0, 10, 0, "A"), Line(1, 5, 0, 15, 0, "B")], Tolerance));
    }

    [Fact]
    public void Merge_UsesTheTolerance()
    {
        LineItem[] lines = [Line(0, 0, 0, 10, 0), Line(1, 5, 0.0005, 15, 0.0005)];

        Assert.Empty(CollinearLineMerger.Merge(lines, Tolerance));
        Assert.Single(CollinearLineMerger.Merge(lines, 0.001));
    }

    [Fact]
    public void Merge_ChainOfOverlaps_BecomesOneLine()
    {
        MergedLine group = Assert.Single(CollinearLineMerger.Merge(
            [Line(2, 8, 0, 20, 0), Line(0, 0, 0, 5, 0), Line(1, 4, 0, 9, 0)],
            Tolerance));

        Assert.Equal(0, group.KeptIndex);
        Assert.Equal(new Point3D(20, 0, 0), group.End);
        Assert.Equal([1, 2], group.RemovedIndices);
    }
}
