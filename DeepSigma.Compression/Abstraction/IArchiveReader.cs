using DeepSigma.Compression.Models;

namespace DeepSigma.Compression.Abstraction;

/// <summary>
/// Reads archive entries sequentially, in the order they appear in the archive.
/// Every archive format supports this forward-only access model.
/// </summary>
/// <remarks>
/// The reader owns the <see cref="ArchiveEntry.DataStream"/> it returns. That stream
/// is valid only until the next call to <see cref="GetNextEntry"/> /
/// <see cref="GetNextEntryAsync"/> or until the reader is disposed, whichever comes
/// first; the reader disposes it at that point. Copy the data if you need it to live
/// longer. This lifetime is identical across all archive formats.
/// </remarks>
public interface IArchiveReader : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Advances to the next entry in the archive.
    /// </summary>
    /// <returns>
    /// The next <see cref="ArchiveEntry"/>, or <c>null</c> when the end of the archive is reached.
    /// The entry's <see cref="ArchiveEntry.DataStream"/> is only valid until the next call or disposal.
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
