using Autodesk.AutoCAD.DatabaseServices;

namespace CadBlockOptimizer.Infrastructure.AutoCad.Flattening;

/// <summary>What an <see cref="IEntityFlattener"/> did with one entity.</summary>
public enum FlattenOutcome
{
    /// <summary>The entity's Z values were changed.</summary>
    Flattened,

    /// <summary>The entity already lay on the target plane.</summary>
    AlreadyFlat,

    /// <summary>The entity cannot be flattened without changing its shape; it was left alone.</summary>
    Skipped,
}

/// <summary>
/// Flattens one kind of entity onto a horizontal plane.
/// </summary>
/// <remarks>
/// <see cref="AcadBlockContentFlattener"/> asks the registered flatteners in
/// order and uses the first whose <see cref="CanFlatten"/> returns
/// <see langword="true"/>. Put specific flatteners before general ones; a new
/// entity type is supported by adding a class to that list.
/// </remarks>
public interface IEntityFlattener
{
    /// <summary>Determines whether this flattener handles <paramref name="entity"/>.</summary>
    /// <param name="entity">The entity to flatten.</param>
    /// <returns><see langword="true"/> when <see cref="Flatten"/> may be called for it.</returns>
    bool CanFlatten(Entity entity);

    /// <summary>Moves the entity onto the plane Z = <paramref name="elevation"/>.</summary>
    /// <param name="entity">The entity, opened for write inside a transaction.</param>
    /// <param name="elevation">The target Z, in the coordinates of the owning block.</param>
    /// <returns>What was done.</returns>
    FlattenOutcome Flatten(Entity entity, double elevation);
}
