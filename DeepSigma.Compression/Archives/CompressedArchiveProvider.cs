using DeepSigma.Compression.Abstraction;

namespace DeepSigma.Compression.Archives;

/// <summary>
/// Provider used to compose seperate archive and compression actions into a single workflow.
/// </summary>
public sealed class CompressedArchiveProvider: IArchiveProvider
{
    private readonly IArchiveProvider _archive;
    private readonly ICompressionProvider _compression;

    public string Format =>
        $"{_archive.Format}.{_compression.Algorithm}";

    public CompressedArchiveProvider(
        IArchiveProvider archive,
        ICompressionProvider compression)
    {
        _archive = archive;
        _compression = compression;
    }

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
