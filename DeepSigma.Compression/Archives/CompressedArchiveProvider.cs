using DeepSigma.Compression.Abstraction;

namespace DeepSigma.Compression.Archives;

/// <summary>
/// Composes an <see cref="IArchiveProvider"/> with an <see cref="ICompressionProvider"/>
/// so that an archive is transparently compressed on write and decompressed on read
/// (for example <c>tar.zstd</c>). From the caller's perspective it behaves like any
/// other archive provider.
/// </summary>
public sealed class CompressedArchiveProvider : IArchiveProvider
{
    private readonly IArchiveProvider _archive;
    private readonly ICompressionProvider _compression;

    /// <inheritdoc />
    public string Format =>
        $"{_archive.Format}.{_compression.Algorithm}";

    /// <summary>
    /// Creates a provider that layers <paramref name="compression"/> over <paramref name="archive"/>.
    /// </summary>
    /// <param name="archive">The underlying archive format provider.</param>
    /// <param name="compression">The compression provider applied around the archive stream.</param>
    public CompressedArchiveProvider(
        IArchiveProvider archive,
        ICompressionProvider compression)
    {
        _archive = archive;
        _compression = compression;
    }

    /// <inheritdoc />
    public IArchiveWriter CreateArchive(
        Stream destination,
        bool leaveOpen = false)
    {
        var compression =
            _compression.CreateCompressionStream(
                destination,
                leaveOpen);

        try
        {
            return _archive.CreateArchive(
                compression,
                leaveOpen: false);
        }
        catch
        {
            compression.Dispose();
            throw;
        }
    }

    /// <inheritdoc />
    public IArchiveReader OpenArchive(
        Stream source,
        bool leaveOpen = false)
    {
        var decompression =
            _compression.CreateDecompressionStream(
                source,
                leaveOpen);

        try
        {
            return _archive.OpenArchive(
                decompression,
                leaveOpen: false);
        }
        catch
        {
            decompression.Dispose();
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IArchiveWriter> CreateArchiveAsync(
        Stream destination,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var compression =
            _compression.CreateCompressionStream(
                destination,
                leaveOpen);

        try
        {
            return await _archive.CreateArchiveAsync(
                compression,
                leaveOpen: false,
                cancellationToken: cancellationToken);
        }
        catch
        {
            await compression.DisposeAsync();
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IArchiveReader> OpenArchiveAsync(
        Stream source,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var decompression =
            _compression.CreateDecompressionStream(
                source,
                leaveOpen);

        try
        {
            return await _archive.OpenArchiveAsync(
                decompression,
                leaveOpen: false,
                cancellationToken: cancellationToken);
        }
        catch
        {
            await decompression.DisposeAsync();
            throw;
        }
    }
}
