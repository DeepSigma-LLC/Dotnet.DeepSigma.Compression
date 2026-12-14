using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Archives.Zip;

/// <summary>
/// An <see cref="IArchiveProvider"/> for the zip format. Zip readers support
/// random access (see <see cref="IRandomAccessArchiveReader"/>) and zip writers
/// support streaming entry creation (see <see cref="IStreamingArchiveWriter"/>),
/// in addition to the sequential and push-based base contracts.
/// </summary>
public sealed class ZipArchiveProvider : IArchiveProvider
{
    private readonly CompressionLevel _level;

    /// <inheritdoc />
    public string Format => "zip";

    /// <summary>
    /// Creates a new <see cref="ZipArchiveProvider"/>.
    /// </summary>
    /// <param name="level">The per-entry compression level. Defaults to <see cref="CompressionLevel.Optimal"/>.</param>
    public ZipArchiveProvider(
        CompressionLevel level = CompressionLevel.Optimal)
    {
        _level = level;
    }

    /// <inheritdoc />
    public IArchiveWriter CreateArchive(
        Stream destination,
        bool leaveOpen = false)
    {
        var archive = new ZipArchive(
            destination,
            ZipArchiveMode.Create,
            leaveOpen);

        return new ZipArchiveWriter(archive, _level);
    }

    /// <inheritdoc />
    public IArchiveReader OpenArchive(
        Stream source,
        bool leaveOpen = false)
    {
        var archive = new ZipArchive(
            source,
            ZipArchiveMode.Read,
            leaveOpen);

        return new ZipArchiveReader(archive);
    }

    /// <inheritdoc />
    public async Task<IArchiveWriter> CreateArchiveAsync(
        Stream destination,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        var archive = await ZipArchive.CreateAsync(
            destination,
            ZipArchiveMode.Create,
            leaveOpen,
            entryNameEncoding: null,
            cancellationToken: cancellationToken);

        return new ZipArchiveWriter(archive, _level);
    }

    /// <inheritdoc />
    public async Task<IArchiveReader> OpenArchiveAsync(
        Stream source,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        var archive = await ZipArchive.CreateAsync(
            source,
            ZipArchiveMode.Read,
            leaveOpen,
            entryNameEncoding: null,
            cancellationToken: cancellationToken);

        return new ZipArchiveReader(archive);
    }
}
