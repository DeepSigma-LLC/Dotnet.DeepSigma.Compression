namespace DeepSigma.Compression.Abstraction;

/// <summary>
/// Writes entries to an archive by pushing a source stream for each entry.
/// Every archive format supports this write model.
/// </summary>
public interface IArchiveWriter : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Adds a file entry whose contents are copied from <paramref name="source"/>.
    /// </summary>
    /// <param name="name">The entry name (path) within the archive, using <c>/</c> as the separator.</param>
    /// <param name="source">The stream whose contents become the entry's data.</param>
    /// <param name="lastModified">
    /// The entry's last-modified time to record, or <c>null</c> to use the format's default.
    /// Note that zip stores timestamps at two-second resolution.
    /// </param>
    void AddEntry(
        string name,
        Stream source,
        DateTimeOffset? lastModified = null);

    /// <summary>
    /// Asynchronously adds a file entry whose contents are copied from <paramref name="source"/>.
    /// </summary>
    /// <param name="name">The entry name (path) within the archive, using <c>/</c> as the separator.</param>
    /// <param name="source">The stream whose contents become the entry's data.</param>
    /// <param name="lastModified">
    /// The entry's last-modified time to record, or <c>null</c> to use the format's default.
    /// Note that zip stores timestamps at two-second resolution.
    /// </param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    Task AddEntryAsync(
        string name,
        Stream source,
        DateTimeOffset? lastModified = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a directory entry.
    /// </summary>
    /// <param name="name">The directory name (path) within the archive.</param>
    /// <param name="lastModified">The entry's last-modified time to record, or <c>null</c> to use the format's default.</param>
    void AddDirectory(string name, DateTimeOffset? lastModified = null);

    /// <summary>
    /// Asynchronously adds a directory entry.
    /// </summary>
    /// <param name="name">The directory name (path) within the archive.</param>
    /// <param name="lastModified">The entry's last-modified time to record, or <c>null</c> to use the format's default.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    Task AddDirectoryAsync(
        string name,
        DateTimeOffset? lastModified = null,
        CancellationToken cancellationToken = default);
}
