
namespace CadBlockOptimizer.Core.Geometry;

public readonly record struct LineSegment3D
    : IGeometry3D
{
    public Point3D StartPoint { get; }

    public Point3D EndPoint { get; }

    public double Length =>
        StartPoint.DistanceTo(EndPoint);

    public LineSegment3D(
        Point3D startPoint,
        Point3D endPoint)
    {
        StartPoint = startPoint;
        EndPoint = endPoint;
    }

    public LineSegment3D Translate(Vector3D offset)
    {
        return new LineSegment3D(
            StartPoint + offset,
            EndPoint + offset);
    }

    IGeometry3D IGeometry3D.Translate(Vector3D offset)
    {
        return Translate(offset);
    }
}


