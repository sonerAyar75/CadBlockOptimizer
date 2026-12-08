
using CadBlockOptimizer.Core.Blocks;
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Blocks;

public class BlockDefinitionTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesBlockDefinition()
    {
        var basePoint = new Point3D(10, 20, 30);

        var definition = new BlockDefinition(
            "BLOCK-001",
            "DOOR-01",
            basePoint);

        Assert.Equal("BLOCK-001", definition.Id);
        Assert.Equal("DOOR-01", definition.Name);
        Assert.Equal(basePoint, definition.BasePoint);
    }

    [Fact]
    public void Constructor_WithEmptyId_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new BlockDefinition(
                "",
                "DOOR-01",
                new Point3D(0, 0, 0)));
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new BlockDefinition(
                "BLOCK-001",
                "",
                new Point3D(0, 0, 0)));
    }

    [Fact]
    public void BlockDefinition_Properties_RemainUnchanged()
    {
        var definition = new BlockDefinition(
            "BLOCK-001",
            "DOOR",
            new Point3D(10, 20, 30));

        Assert.Equal("BLOCK-001", definition.Id);
        Assert.Equal("DOOR", definition.Name);
        Assert.Equal(
            new Point3D(10, 20, 30),
            definition.BasePoint);
    }


    [Fact]
    public void Constructor_WithoutGeometry_CreatesEmptyCollection()
    {
        var definition = new BlockDefinition(
            "BLOCK-001",
            "DOOR",
            new Point3D(0, 0, 0));

        Assert.NotNull(definition.Geometries);
        Assert.Equal(0, definition.GeometryCount);
    }


    [Fact]
    public void Constructor_WithGeometry_StoresGeometry()
    {
        var geometry = new BlockGeometryCollection();

        geometry.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        var definition = new BlockDefinition(
            "BLOCK-001",
            "DOOR",
            new Point3D(0, 0, 0),
            geometry);

        Assert.Equal(1, definition.GeometryCount);
        Assert.Single(definition.Geometries);
    }

    [Fact]
    public void AddGeometry_AddsGeometryToDefinition()
    {
        var definition = new BlockDefinition(
            "BLOCK-001",
            "DOOR",
            new Point3D(0, 0, 0));

        definition.AddGeometry(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        Assert.Equal(1, definition.GeometryCount);
    }

    [Fact]
    public void Geometries_ReturnsReadOnlyCollection()
    {
        var definition = new BlockDefinition(
            "BLOCK-001",
            "DOOR",
            new Point3D(0, 0, 0));

        definition.AddGeometry(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        var geometries = definition.Geometries;

        var readOnlyList =
            Assert.IsAssignableFrom<IList<IGeometry3D>>(geometries);

        Assert.Throws<NotSupportedException>(() =>
            readOnlyList.Clear());

        Assert.Equal(1, definition.GeometryCount);
    }


    [Fact]
    public void Constructor_WithNullGeometry_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new BlockDefinition(
                "BLOCK-001",
                "DOOR",
                new Point3D(0, 0, 0),
                null!));
    }

    [Fact]
    public void Constructor_WithGeometry_CopiesCollection()
    {
        // Arrange
        var sourceGeometry = new BlockGeometryCollection();

        sourceGeometry.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        var definition = new BlockDefinition(
            "DEF-01",
            "DOOR",
            new Point3D(0, 0, 0),
            sourceGeometry);

        // Act
        sourceGeometry.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(0, 10, 0)));

        // Assert
        Assert.Equal(1, definition.GeometryCount);
        Assert.Equal(2, sourceGeometry.Count);
    }

    [Fact]
    public void TranslateGeometry_MovesAllGeometries()
    {
        var definition = new BlockDefinition(
            "DEF-1",
            "DOOR",
            new Point3D(0, 0, 0));

        definition.AddGeometry(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        definition.AddGeometry(
            new Circle3D(
                new Point3D(5, 5, 0),
                2,
                new Vector3D(0, 0, 1)));

        definition.TranslateGeometry(
            new Vector3D(10, 20, 5));

        var line = Assert.IsType<LineSegment3D>(
            definition.Geometries[0]);

        var circle = Assert.IsType<Circle3D>(
            definition.Geometries[1]);

        Assert.Equal(new Point3D(10, 20, 5), line.StartPoint);
        Assert.Equal(new Point3D(20, 20, 5), line.EndPoint);
        Assert.Equal(new Point3D(15, 25, 5), circle.Center);
    }


    [Fact]
    public void ChangeBasePoint_KeepsDefinitionOrigin()
    {
        var definition = new BlockDefinition(
            "DEF-1",
            "DOOR",
            new Point3D(10, 10, 0));

        definition.ChangeBasePoint(
            new Point3D(20, 30, 0));

        Assert.Equal(
            new Point3D(10, 10, 0),
            definition.BasePoint);
    }

    [Fact]
    public void ChangeBasePoint_MovesSelectedPointOntoBasePoint()
    {
        var definition = new BlockDefinition(
            "DEF-1",
            "DOOR",
            new Point3D(10, 10, 0));

        definition.AddGeometry(
            new LineSegment3D(
                new Point3D(20, 30, 0),
                new Point3D(40, 30, 0)));

        definition.ChangeBasePoint(
            new Point3D(20, 30, 0));

        var line = Assert.IsType<LineSegment3D>(
            definition.Geometries[0]);

        Assert.Equal(definition.BasePoint, line.StartPoint);
    }

    [Fact]
    public void ChangeBasePoint_TranslatesGeometryInOppositeDirection()
    {
        var definition = new BlockDefinition(
            "DEF-1",
            "DOOR",
            new Point3D(10, 10, 0));

        definition.AddGeometry(
            new LineSegment3D(
                new Point3D(10, 10, 0),
                new Point3D(20, 10, 0)));

        definition.ChangeBasePoint(
            new Point3D(20, 30, 0));

        var line = Assert.IsType<LineSegment3D>(
            definition.Geometries[0]);

        Assert.Equal(
            new Point3D(0, -10, 0),
            line.StartPoint);

        Assert.Equal(
            new Point3D(10, -10, 0),
            line.EndPoint);
    }

    [Fact]
    public void ChangeBasePoint_WithSamePoint_DoesNotChangeGeometry()
    {
        var definition = new BlockDefinition(
            "DEF-1",
            "DOOR",
            new Point3D(10, 10, 0));

        definition.AddGeometry(
            new Circle3D(
                new Point3D(15, 15, 0),
                5,
                new Vector3D(0, 0, 1)));

        definition.ChangeBasePoint(
            new Point3D(10, 10, 0));

        var circle = Assert.IsType<Circle3D>(
            definition.Geometries[0]);

        Assert.Equal(
            new Point3D(15, 15, 0),
            circle.Center);
    }


}

