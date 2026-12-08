using CadBlockOptimizer.Domain.Blocks;

namespace CadBlockOptimizer.Application.Flattening;

/// <summary>Input of <see cref="FlattenBlockUseCase"/>.</summary>
/// <param name="ReferenceId">A reference of the block whose definition is flattened.</param>
public sealed record FlattenBlockRequest(CadObjectId ReferenceId);
