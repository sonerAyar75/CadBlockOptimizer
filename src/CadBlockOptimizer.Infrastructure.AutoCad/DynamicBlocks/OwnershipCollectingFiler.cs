using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace CadBlockOptimizer.Infrastructure.AutoCad.DynamicBlocks;

/// <summary>
/// A write-only <see cref="DwgFiler"/> that records the objects an object owns.
/// </summary>
/// <remarks>
/// Dynamic block parameters, grips and actions have no managed wrapper, so
/// they cannot be enumerated through the .NET API. Every object, however,
/// writes the ids of the objects it owns when it is filed out. Calling
/// <see cref="DBObject.DwgOut(DwgFiler)"/> with this filer therefore reveals
/// them without modifying anything. Reading is not supported.
/// </remarks>
internal sealed class OwnershipCollectingFiler : DwgFiler
{
    private readonly List<ObjectId> _ownedIds = [];

    /// <summary>Gets the ids written as hard or soft ownership references.</summary>
    public IReadOnlyList<ObjectId> OwnedIds => _ownedIds;

    //! \cond FILER_OVERRIDES  (DwgFiler plumbing: ownership ids are recorded, everything else is ignored)

    public override ErrorStatus FilerStatus { get => ErrorStatus.OK; set { } }

    public override FilerType FilerType => FilerType.CopyFiler;

    public override long Position => 0;

    public override void ResetFilerStatus()
    {
    }

    public override void Seek(long offset, int method) => throw ReadNotSupported();

    public override void WriteHardOwnershipId(ObjectId value) => Collect(value);

    public override void WriteSoftOwnershipId(ObjectId value) => Collect(value);

    public override void WriteHardPointerId(ObjectId value)
    {
    }

    public override void WriteSoftPointerId(ObjectId value)
    {
    }

    public override void WriteAddress(IntPtr value)
    {
    }

    public override void WriteBinaryChunk(byte[] chunk)
    {
    }

    public override void WriteBoolean(bool value)
    {
    }

    public override void WriteByte(byte value)
    {
    }

    public override void WriteBytes(byte[] value)
    {
    }

    public override void WriteDouble(double value)
    {
    }

    public override void WriteHandle(Handle handle)
    {
    }

    public override void WriteInt16(short value)
    {
    }

    public override void WriteInt32(int value)
    {
    }

    public override void WriteInt64(long value)
    {
    }

    public override void WritePoint2d(Point2d value)
    {
    }

    public override void WritePoint3d(Point3d value)
    {
    }

    public override void WriteScale3d(Scale3d value)
    {
    }

    public override void WriteString(string value)
    {
    }

    public override void WriteUInt16(ushort value)
    {
    }

    public override void WriteUInt32(uint value)
    {
    }

    public override void WriteUInt64(ulong value)
    {
    }

    public override void WriteVector2d(Vector2d value)
    {
    }

    public override void WriteVector3d(Vector3d value)
    {
    }

    public override IntPtr ReadAddress() => throw ReadNotSupported();

    public override byte[] ReadBinaryChunk() => throw ReadNotSupported();

    public override bool ReadBoolean() => throw ReadNotSupported();

    public override byte ReadByte() => throw ReadNotSupported();

    public override void ReadBytes(byte[] value) => throw ReadNotSupported();

    public override double ReadDouble() => throw ReadNotSupported();

    public override Handle ReadHandle() => throw ReadNotSupported();

    public override ObjectId ReadHardOwnershipId() => throw ReadNotSupported();

    public override ObjectId ReadHardPointerId() => throw ReadNotSupported();

    public override short ReadInt16() => throw ReadNotSupported();

    public override int ReadInt32() => throw ReadNotSupported();

    public override long ReadInt64() => throw ReadNotSupported();

    public override Point2d ReadPoint2d() => throw ReadNotSupported();

    public override Point3d ReadPoint3d() => throw ReadNotSupported();

    public override Scale3d ReadScale3d() => throw ReadNotSupported();

    public override ObjectId ReadSoftOwnershipId() => throw ReadNotSupported();

    public override ObjectId ReadSoftPointerId() => throw ReadNotSupported();

    public override string ReadString() => throw ReadNotSupported();

    public override ushort ReadUInt16() => throw ReadNotSupported();

    public override uint ReadUInt32() => throw ReadNotSupported();

    public override ulong ReadUInt64() => throw ReadNotSupported();

    public override Vector2d ReadVector2d() => throw ReadNotSupported();

    public override Vector3d ReadVector3d() => throw ReadNotSupported();

    //! \endcond

    private static NotSupportedException ReadNotSupported() =>
        new("OwnershipCollectingFiler only records data written by DwgOut.");

    private void Collect(ObjectId id)
    {
        if (!id.IsNull)
        {
            _ownedIds.Add(id);
        }
    }
}
