using DeepSigma.Compression.Abstraction;
using System.Formats.Tar;

namespace DeepSigma.Compression.Archives.Tar;

/// <summary>
/// An <see cref="IArchiveProvider"/> for the tar format (PAX entries).
/// Tar is a streaming format: entries are read and written sequentially.
/// </summary>
public sealed class TarArchiveProvider : IArchiveProvider
{
    /// <inheritdoc />
    public string Format => "tar";

    /// <inheritdoc />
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

    /// <inheritdoc />
    public IArchiveReader OpenArchive(
        Stream source,
        bool leaveOpen = false)
    {
        return new TarArchiveReader(
            new TarReader(source, leaveOpen));
    }

    /// <inheritdoc />
    public Task<IArchiveWriter> CreateArchiveAsync(
        Stream destination,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            CreateArchive(destination, leaveOpen));
    }

    /// <inheritdoc />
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
