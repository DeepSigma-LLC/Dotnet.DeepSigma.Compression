namespace DeepSigma.Compression.Abstraction;

/// <summary>
/// An <see cref="IArchiveWriter"/> that additionally supports creating an entry
/// and writing its contents directly to a returned stream, rather than copying
/// from an existing source stream.
/// </summary>
public interface IStreamingArchiveWriter : IArchiveWriter
{
    /// <summary>
    /// Creates a new entry and returns a write stream for its contents.
    /// </summary>
    /// <param name="name">The entry name (path) within the archive.</param>
    /// <returns>A write stream for the entry's data; dispose it to finish the entry.</returns>
    Stream CreateEntry(string name);

    /// <summary>
    /// Asynchronously creates a new entry and returns a write stream for its contents.
    /// </summary>
    /// <param name="name">The entry name (path) within the archive.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that resolves to a write stream for the entry's data; dispose it to finish the entry.</returns>
    Task<Stream> CreateEntryAsync(string name, CancellationToken cancellationToken = default);
}
