
using CadBlockOptimizer.Core.Blocks;
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Blocks;

public class BlockGeometryCollectionTests
{
    [Fact]
    public void Add_WithValidGeometry_IncreasesCount()
    {
        var collection = new BlockGeometryCollection();

        collection.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        Assert.Equal(1, collection.Count);
    }

    [Fact]
    public void Add_WithNullGeometry_ThrowsException()
    {
        var collection = new BlockGeometryCollection();

        Assert.Throws<ArgumentNullException>(() =>
            collection.Add(null!));
    }

    [Fact]
    public void Add_SupportsDifferentGeometryTypes()
    {
        var collection = new BlockGeometryCollection();

        collection.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        collection.Add(
            new Circle3D(
                new Point3D(5, 5, 0),
                3,
                new Vector3D(0, 0, 1)));

        collection.Add(
            new Arc3D(
                new Point3D(10, 10, 0),
                5,
                new Vector3D(0, 0, 1),
                0,
                Math.PI / 2));

        Assert.Equal(3, collection.Count);
    }

    [Fact]
    public void GetAll_ReturnsAllGeometries()
    {
        var collection = new BlockGeometryCollection();

        collection.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        var result = collection.GetAll();

        Assert.Single(result);
    }

    [Fact]
    public void GetAll_ReturnsReadOnlyCollection()
    {
        var collection = new BlockGeometryCollection();

        collection.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        var result = collection.GetAll();

        Assert.IsAssignableFrom<IList<IGeometry3D>>(result);

        Assert.Throws<NotSupportedException>(() =>
            ((IList<IGeometry3D>)result).Clear());

        Assert.Equal(1, collection.Count);
    }


    [Fact]
    public void Translate_MovesAllGeometries()
    {
        var collection = new BlockGeometryCollection();

        collection.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        collection.Add(
            new Circle3D(
                new Point3D(5, 5, 0),
                2,
                new Vector3D(0, 0, 1)));

        collection.Translate(new Vector3D(10, 20, 5));

        var geometries = collection.GetAll();

        var line = Assert.IsType<LineSegment3D>(
            geometries[0]);

        var circle = Assert.IsType<Circle3D>(
            geometries[1]);

        Assert.Equal(new Point3D(10, 20, 5), line.StartPoint);
        Assert.Equal(new Point3D(20, 20, 5), line.EndPoint);

        Assert.Equal(new Point3D(15, 25, 5), circle.Center);
        Assert.Equal(2, circle.Radius);
        Assert.Equal(new Vector3D(0, 0, 1), circle.Normal);
    }

    [Fact]
    public void Translate_WithEmptyCollection_DoesNotThrow()
    {
        var collection = new BlockGeometryCollection();

        collection.Translate(new Vector3D(10, 20, 5));

        Assert.Equal(0, collection.Count);
    }

    [Fact]
    public void Translate_PreservesGeometryCount()
    {
        var collection = new BlockGeometryCollection();

        collection.Add(
            new LineSegment3D(
                new Point3D(0, 0, 0),
                new Point3D(10, 0, 0)));

        collection.Add(
            new Circle3D(
                new Point3D(5, 5, 0),
                2,
                new Vector3D(0, 0, 1)));

        int originalCount = collection.Count;

        collection.Translate(new Vector3D(10, 20, 5));

        Assert.Equal(originalCount, collection.Count);
    }

}

