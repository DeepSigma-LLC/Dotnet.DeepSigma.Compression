using DeepSigma.Compression.Models;

namespace DeepSigma.Compression.Abstraction;

/// <summary>
/// Reads archive entries sequentially, in the order they appear in the archive.
/// Every archive format supports this forward-only access model.
/// </summary>
public interface IArchiveReader : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Advances to the next entry in the archive.
    /// </summary>
    /// <returns>
    /// The next <see cref="ArchiveEntry"/>, or <c>null</c> when the end of the archive is reached.
    /// The entry's <see cref="ArchiveEntry.DataStream"/> is only valid until the next call.
    /// </returns>
    ArchiveEntry? GetNextEntry();

    /// <summary>
    /// Asynchronously advances to the next entry in the archive.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>
    /// The next <see cref="ArchiveEntry"/>, or <c>null</c> when the end of the archive is reached.
    /// </returns>
    ValueTask<ArchiveEntry?> GetNextEntryAsync(
        CancellationToken cancellationToken = default);
}
