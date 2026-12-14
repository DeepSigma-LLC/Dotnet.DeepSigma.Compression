using DeepSigma.Compression.Abstraction;
using System.Formats.Tar;

namespace DeepSigma.Compression.Archives.Tar;

public sealed class TarArchiveProvider
    : IArchiveProvider
{
    public string Format => "tar";

    public IArchiveWriter CreateArchive(
        Stream destination,
        bool leaveOpen = false)
    {
        return new TarArchiveWriter(
            new TarWriter(
                destination,
                TarEntryFormat.Pax,
                leaveOpen));
    }

    public IArchiveReader OpenArchive(
        Stream source,
        bool leaveOpen = false)
    {
        return new TarArchiveReader(
            new TarReader(source, leaveOpen));
    }

    public Task<IArchiveWriter> CreateArchiveAsync(
        Stream destination,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            CreateArchive(destination, leaveOpen));
    }

    public Task<IArchiveReader> OpenArchiveAsync(
        Stream source,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            OpenArchive(source, leaveOpen));
    }
}