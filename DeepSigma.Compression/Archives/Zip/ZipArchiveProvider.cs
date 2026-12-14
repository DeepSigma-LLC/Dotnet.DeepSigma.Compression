using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Archives.Zip;


public sealed class ZipArchiveProvider
    : IArchiveProvider
{
    private readonly CompressionLevel _level;

    public string Format => "zip";

    public ZipArchiveProvider(
        CompressionLevel level = CompressionLevel.Optimal)
    {
        _level = level;
    }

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
