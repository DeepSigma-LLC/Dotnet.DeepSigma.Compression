namespace DeepSigma.Compression.Abstraction;

/// <summary>
/// Abstraction over an archive format (for example tar or zip). Implementations
/// create writers and open readers over a stream without the caller depending on
/// a specific format.
/// </summary>
public interface IArchiveProvider
{
    /// <summary>
    /// The short name of the archive format (for example <c>"tar"</c> or <c>"zip"</c>).
    /// Composed providers may report a dotted name such as <c>"tar.zstd"</c>.
    /// </summary>
    string Format { get; }

    /// <summary>
    /// Creates a writer that appends entries to a new archive written to <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The stream that receives the archive bytes.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="destination"/> open after the writer is disposed.</param>
    /// <returns>A writer for the new archive.</returns>
    IArchiveWriter CreateArchive(Stream destination, bool leaveOpen = false);

    /// <summary>
    /// Opens a reader over an existing archive contained in <paramref name="source"/>.
    /// </summary>
    /// <param name="source">The stream containing the archive bytes.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="source"/> open after the reader is disposed.</param>
    /// <returns>A reader for the archive.</returns>
    IArchiveReader OpenArchive(Stream source, bool leaveOpen = false);

    /// <summary>
    /// Asynchronously creates a writer that appends entries to a new archive written to <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The stream that receives the archive bytes.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="destination"/> open after the writer is disposed.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that resolves to a writer for the new archive.</returns>
    Task<IArchiveWriter> CreateArchiveAsync(Stream destination, bool leaveOpen = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens a reader over an existing archive contained in <paramref name="source"/>.
    /// </summary>
    /// <param name="source">The stream containing the archive bytes.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="source"/> open after the reader is disposed.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that resolves to a reader for the archive.</returns>
    Task<IArchiveReader> OpenArchiveAsync(Stream source, bool leaveOpen = false, CancellationToken cancellationToken = default);
}
