
using CadBlockOptimizer.Core.Blocks;
using CadBlockOptimizer.Core.Geometry;

namespace CadBlockOptimizer.Core.Tests.Blocks;

public class BlockModelTests
{
    private static BlockDefinition CreateDefinition(
        string id,
        string name)
    {
        return new BlockDefinition(
            id,
            name,
            new Point3D(0, 0, 0));
    }

    private static BlockReference CreateReference(
        string id,
        string definitionId)
    {
        return new BlockReference(
            id,
            definitionId,
            Transform3D.Identity);
    }

    [Fact]
    public void AddDefinition_IncreasesDefinitionCount()
    {
        var model = new BlockModel();

        model.AddDefinition(
            CreateDefinition("BLOCK-001", "DOOR"));

        Assert.Equal(1, model.DefinitionCount);
    }

    [Fact]
    public void AddReference_WithExistingDefinition_IncreasesReferenceCount()
    {
        var model = new BlockModel();

        model.AddDefinition(
            CreateDefinition("BLOCK-001", "DOOR"));

        model.AddReference(
            CreateReference("REF-001", "BLOCK-001"));

        Assert.Equal(1, model.ReferenceCount);
    }

    [Fact]
    public void AddReference_WithUnknownDefinition_ThrowsException()
    {
        var model = new BlockModel();

        Assert.Throws<InvalidOperationException>(() =>
            model.AddReference(
                CreateReference("REF-001", "BLOCK-001")));
    }

    [Fact]
    public void AddReference_WithNullReference_ThrowsException()
    {
        var model = new BlockModel();

        Assert.Throws<ArgumentNullException>(() =>
            model.AddReference(null!));
    }

    [Fact]
    public void FindDefinition_WithExistingId_ReturnsDefinition()
    {
        var model = new BlockModel();

        var definition = CreateDefinition("BLOCK-001", "DOOR");
        model.AddDefinition(definition);

        var result = model.FindDefinition("BLOCK-001");

        Assert.Same(definition, result);
    }

    [Fact]
    public void FindReference_WithExistingId_ReturnsReference()
    {
        var model = new BlockModel();

        model.AddDefinition(
            CreateDefinition("BLOCK-001", "DOOR"));

        var reference = CreateReference("REF-001", "BLOCK-001");
        model.AddReference(reference);

        var result = model.FindReference("REF-001");

        Assert.Same(reference, result);
    }

    [Fact]
    public void GetReferences_ReturnsReferencesOfDefinition()
    {
        var model = new BlockModel();

        model.AddDefinition(
            CreateDefinition("BLOCK-001", "DOOR"));

        model.AddDefinition(
            CreateDefinition("BLOCK-002", "WINDOW"));

        model.AddReference(
            CreateReference("REF-001", "BLOCK-001"));

        model.AddReference(
            CreateReference("REF-002", "BLOCK-002"));

        model.AddReference(
            CreateReference("REF-003", "BLOCK-001"));

        var result = model.GetReferences("BLOCK-001");

        Assert.Equal(2, result.Count);

        Assert.All(result, reference =>
            Assert.Equal("BLOCK-001", reference.DefinitionId));
    }

    [Fact]
    public void GetReferences_WithUnknownDefinition_ThrowsException()
    {
        var model = new BlockModel();

        Assert.Throws<KeyNotFoundException>(() =>
            model.GetReferences("BLOCK-001"));
    }

    [Fact]
    public void AddDefinition_WithDuplicateId_ThrowsException()
    {
        var model = new BlockModel();

        model.AddDefinition(
            CreateDefinition("BLOCK-001", "DOOR"));

        Assert.Throws<InvalidOperationException>(() =>
            model.AddDefinition(
                CreateDefinition("BLOCK-001", "WINDOW")));
    }

    [Fact]
    public void AddReference_WithDuplicateId_ThrowsException()
    {
        var model = new BlockModel();

        model.AddDefinition(
            CreateDefinition("BLOCK-001", "DOOR"));

        model.AddReference(
            CreateReference("REF-001", "BLOCK-001"));

        Assert.Throws<InvalidOperationException>(() =>
            model.AddReference(
                CreateReference("REF-001", "BLOCK-001")));
    }


    [Fact]
    public void AddDefinition_WithNullDefinition_ThrowsException()
    {
        var model = new BlockModel();

        Assert.Throws<ArgumentNullException>(() =>
            model.AddDefinition(null!));
    }

    [Fact]
    public void GetReferences_WithExistingDefinitionButNoReferences_ReturnsEmptyList()
    {
        var model = new BlockModel();

        model.AddDefinition(
            CreateDefinition("BLOCK-001", "DOOR"));

        var result = model.GetReferences("BLOCK-001");

        Assert.Empty(result);
    }

    [Fact]
    public void AddDefinition_WithDuplicateId_PreservesOriginalDefinition()
    {
        var model = new BlockModel();

        var original = new BlockDefinition(
            "BLOCK-001",
            "DOOR",
            new Point3D(10, 20, 30));

        var duplicate = new BlockDefinition(
            "BLOCK-001",
            "WINDOW",
            new Point3D(50, 60, 70));

        model.AddDefinition(original);

        Assert.Throws<InvalidOperationException>(() =>
            model.AddDefinition(duplicate));

        var result = model.FindDefinition("BLOCK-001");

        Assert.Same(original, result);
        Assert.Equal("DOOR", result!.Name);
        Assert.Equal(new Point3D(10, 20, 30), result.BasePoint);
    }


    [Fact]
    public void ChangeBlockBasePoint_PreservesWorldPositionsOfAllReferences()
    {
        // Arrange
        var model = new BlockModel();

        var definition = new BlockDefinition(
            "DEF-1",
            "DOOR",
            new Point3D(10, 10, 0));

        definition.AddGeometry(
            new LineSegment3D(
                new Point3D(10, 10, 0),
                new Point3D(20, 10, 0)));

        model.AddDefinition(definition);

        var transform1 =
            Transform3D.CreateTranslation(100, 200, 0)
            * Transform3D.CreateRotationZ(Math.PI / 4)
            * Transform3D.CreateScale(2, 2, 1);

        var transform2 =
            Transform3D.CreateTranslation(500, 300, 0)
            * Transform3D.CreateRotationZ(Math.PI / 6);

        var reference1 = new BlockReference(
            "REF-1", "DEF-1", transform1);

        var reference2 = new BlockReference(
            "REF-2", "DEF-1", transform2);

        model.AddReference(reference1);
        model.AddReference(reference2);

        var originalLocalPoint = new Point3D(15, 10, 0);

        var originalWorldPoint1 =
            transform1.TransformPoint(originalLocalPoint);

        var originalWorldPoint2 =
            transform2.TransformPoint(originalLocalPoint);

        // Act
        model.ChangeBlockBasePoint(
            "DEF-1",
            new Point3D(20, 30, 0));

        // Assert
        var updatedLocalPoint =
            new Point3D(5, -10, 0);

        var updatedWorldPoint1 =
            reference1.Transform.TransformPoint(updatedLocalPoint);

        var updatedWorldPoint2 =
            reference2.Transform.TransformPoint(updatedLocalPoint);

        Assert.True(
            GeometryComparer.ArePointsEqual(
                originalWorldPoint1,
                updatedWorldPoint1,
                GeometryTolerance.Default));

        Assert.True(
            GeometryComparer.ArePointsEqual(
                originalWorldPoint2,
                updatedWorldPoint2,
                GeometryTolerance.Default));

        Assert.Equal(
            new Point3D(10, 10, 0),
            definition.BasePoint);

        // The insertion point now sits on the picked point.
        Assert.True(
            GeometryComparer.ArePointsEqual(
                transform1.TransformPoint(new Point3D(20, 30, 0)),
                reference1.Transform.TransformPoint(definition.BasePoint),
                GeometryTolerance.Default));

        Assert.True(
            GeometryComparer.ArePointsEqual(
                transform2.TransformPoint(new Point3D(20, 30, 0)),
                reference2.Transform.TransformPoint(definition.BasePoint),
                GeometryTolerance.Default));

        Assert.Equal(2, model.ReferenceCount);
    }

    [Fact]
    public void ChangeBlockBasePoint_WithUnknownDefinition_ThrowsException()
    {
        var model = new BlockModel();

        Assert.Throws<KeyNotFoundException>(() =>
            model.ChangeBlockBasePoint(
                "UNKNOWN",
                new Point3D(10, 10, 0)));
    }

    [Fact]
    public void ChangeBlockBasePoint_PreservesWorldPositionOfCircle()
    {
        // Arrange
        var model = new BlockModel();

        var definition = new BlockDefinition(
            "DEF-1",
            "CIRCLE_BLOCK",
            new Point3D(10, 10, 0));

        var originalCircle = new Circle3D(
            new Point3D(15, 15, 0),
            5,
            new Vector3D(0, 0, 1));

        definition.AddGeometry(originalCircle);
        model.AddDefinition(definition);

        var transform =
            Transform3D.CreateTranslation(100, 200, 0)
            * Transform3D.CreateRotationZ(Math.PI / 4)
            * Transform3D.CreateScale(2, 2, 1);

        var reference = new BlockReference(
            "REF-1",
            "DEF-1",
            transform);

        model.AddReference(reference);

        var originalWorldCenter =
            transform.TransformPoint(originalCircle.Center);

        // Act
        model.ChangeBlockBasePoint(
            "DEF-1",
            new Point3D(20, 30, 0));

        // Assert
        var updatedCircle = Assert.IsType<Circle3D>(
            definition.Geometries[0]);

        var updatedWorldCenter =
            reference.Transform.TransformPoint(updatedCircle.Center);

        Assert.True(
            GeometryComparer.ArePointsEqual(
                originalWorldCenter,
                updatedWorldCenter,
                GeometryTolerance.Default));

        Assert.Equal(originalCircle.Radius, updatedCircle.Radius);
        Assert.Equal(originalCircle.Normal, updatedCircle.Normal);
    }

    [Fact]
    public void ChangeBlockBasePoint_PreservesWorldPositionOfArc()
    {
        // Arrange
        var model = new BlockModel();

        var definition = new BlockDefinition(
            "DEF-1",
            "ARC_BLOCK",
            new Point3D(10, 10, 0));

        var originalArc = new Arc3D(
            new Point3D(15, 15, 0),
            5,
            new Vector3D(0, 0, 1),
            0,
            Math.PI / 2);

        definition.AddGeometry(originalArc);
        model.AddDefinition(definition);

        var transform =
            Transform3D.CreateTranslation(100, 200, 50)
            * Transform3D.CreateRotationY(Math.PI / 6)
            * Transform3D.CreateRotationZ(Math.PI / 4)
            * Transform3D.CreateScale(2, 2, 1);

        var reference = new BlockReference(
            "REF-1",
            "DEF-1",
            transform);

        model.AddReference(reference);

        var originalWorldCenter =
            transform.TransformPoint(originalArc.Center);

        // Act
        model.ChangeBlockBasePoint(
            "DEF-1",
            new Point3D(20, 30, 0));

        // Assert
        var updatedArc = Assert.IsType<Arc3D>(
            definition.Geometries[0]);

        var updatedWorldCenter =
            reference.Transform.TransformPoint(updatedArc.Center);

        Assert.True(
            GeometryComparer.ArePointsEqual(
                originalWorldCenter,
                updatedWorldCenter,
                GeometryTolerance.Default));

        Assert.Equal(originalArc.Radius, updatedArc.Radius);
        Assert.Equal(originalArc.Normal, updatedArc.Normal);
        Assert.Equal(originalArc.StartAngleRadians, updatedArc.StartAngleRadians);
        Assert.Equal(originalArc.EndAngleRadians, updatedArc.EndAngleRadians);
    }


}

