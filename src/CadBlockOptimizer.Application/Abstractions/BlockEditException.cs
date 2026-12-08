namespace CadBlockOptimizer.Application.Abstractions;

/// <summary>
/// Raised by infrastructure adapters when the drawing cannot be read or changed.
/// </summary>
public sealed class BlockEditException : Exception
{
    /// <summary>Initializes a new instance with no message.</summary>
    public BlockEditException()
    {
    }

    /// <summary>Initializes a new instance.</summary>
    /// <param name="message">A description of the failure.</param>
    public BlockEditException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance that wraps another exception.</summary>
    /// <param name="message">A description of the failure.</param>
    /// <param name="innerException">The underlying exception.</param>
    public BlockEditException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
