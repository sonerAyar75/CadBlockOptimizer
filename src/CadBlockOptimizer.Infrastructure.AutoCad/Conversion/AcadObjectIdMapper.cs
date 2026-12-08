using System.Globalization;
using Autodesk.AutoCAD.DatabaseServices;
using CadBlockOptimizer.Application.Abstractions;
using CadBlockOptimizer.Domain.Blocks;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Conversion;

/// <summary>
/// Maps AutoCAD <see cref="ObjectId"/> values to <see cref="CadObjectId"/> and
/// back, using the object handle (stable for the lifetime of the drawing).
/// </summary>
public static class AcadObjectIdMapper
{
    /// <summary>Converts an AutoCAD object id to a domain id.</summary>
    /// <param name="id">A valid AutoCAD object id.</param>
    /// <returns>The domain id holding the object's handle.</returns>
    public static CadObjectId ToDomain(ObjectId id) =>
        new(id.Handle.Value.ToString("X", CultureInfo.InvariantCulture));

    /// <summary>Resolves a domain id in a database.</summary>
    /// <param name="database">The database that owns the object.</param>
    /// <param name="id">The domain id to resolve.</param>
    /// <returns>The AutoCAD object id.</returns>
    /// <exception cref="BlockEditException">The id is malformed or the object no longer exists.</exception>
    public static ObjectId ToAcad(Database database, CadObjectId id)
    {
        ArgumentNullException.ThrowIfNull(database);

        if (!long.TryParse(id.Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out long handle) ||
            !database.TryGetObjectId(new Handle(handle), out ObjectId objectId) ||
            objectId.IsErased)
        {
            throw new BlockEditException($"Object '{id}' was not found in the drawing.");
        }

        return objectId;
    }
}
