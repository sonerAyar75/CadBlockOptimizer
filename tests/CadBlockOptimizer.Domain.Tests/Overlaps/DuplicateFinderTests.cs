using CadBlockOptimizer.Domain.Overlaps;

namespace CadBlockOptimizer.Domain.Tests.Overlaps;

public class DuplicateFinderTests
{
    private const double Tolerance = 1e-6;

    private static ShapeItem Circle(int index, double x, double radius, string key = "A") =>
        new(index, "Circle", key, [x, 0, 0, radius, 0, 0, 1]);

    [Fact]
    public void FindDuplicates_KeepsTheLowestIndex()
    {
        Assert.Equal([1, 4], DuplicateFinder.FindDuplicates([Circle(4, 0, 5), Circle(1, 0, 5), Circle(0, 0, 5)], Tolerance));
    }

    [Fact]
    public void FindDuplicates_RequiresSameKindPropertiesAndGeometry()
    {
        ShapeItem[] items =
        [
            Circle(0, 0, 5),
            Circle(1, 0, 6),
            Circle(2, 0, 5, "B"),
            new(3, "Arc", "A", [0, 0, 0, 5, 0, 0, 1]),
        ];

        Assert.Empty(DuplicateFinder.FindDuplicates(items, Tolerance));
    }

    [Fact]
    public void FindDuplicates_UsesTheTolerance()
    {
        ShapeItem[] items = [Circle(0, 0, 5), Circle(1, 0.0005, 5)];

        Assert.Empty(DuplicateFinder.FindDuplicates(items, Tolerance));
        Assert.Equal([1], DuplicateFinder.FindDuplicates(items, 0.001));
    }

    [Fact]
    public void Canonical_PicksTheSameSignatureForBothDirections()
    {
        double[] forward = [0, 0, 10, 0];
        double[] reverse = [10, 0, 0, 0];

        Assert.Same(forward, DuplicateFinder.Canonical(forward, reverse));
        Assert.Same(forward, DuplicateFinder.Canonical(reverse, forward));
    }
}
