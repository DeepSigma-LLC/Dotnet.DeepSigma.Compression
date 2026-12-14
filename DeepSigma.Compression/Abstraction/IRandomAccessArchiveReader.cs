namespace DeepSigma.Compression.Abstraction;

/// <summary>
/// An <see cref="IArchiveReader"/> that additionally supports random access to
/// entries by name. Formats with a central directory (for example zip) can
/// implement this; streaming formats (for example tar) generally cannot.
/// </summary>
public interface IRandomAccessArchiveReader : IArchiveReader
{
    /// <summary>
    /// The names of all entries in the archive.
    /// </summary>
    IEnumerable<string> Entries { get; }

    /// <summary>
    /// Opens a read stream over the entry with the given name.
    /// </summary>
    /// <param name="name">The entry name to open.</param>
    /// <returns>A read stream over the entry's data.</returns>
    /// <exception cref="FileNotFoundException">No entry with the given name exists.</exception>
    Stream OpenEntry(string name);

    /// <summary>
    /// Asynchronously opens a read stream over the entry with the given name.
    /// </summary>
    /// <param name="name">The entry name to open.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that resolves to a read stream over the entry's data.</returns>
    /// <exception cref="FileNotFoundException">No entry with the given name exists.</exception>
    Task<Stream> OpenEntryAsync(
        string name,
        CancellationToken cancellationToken = default);
}
