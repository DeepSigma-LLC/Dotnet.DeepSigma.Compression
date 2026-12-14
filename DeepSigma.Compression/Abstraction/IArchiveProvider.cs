
namespace DeepSigma.Compression.Abstraction;

public interface IArchiveProvider
{
    string Format { get; }

    IArchiveWriter CreateArchive(Stream destination, bool leaveOpen = false);

    IArchiveReader OpenArchive(Stream source, bool leaveOpen = false);

    Task<IArchiveWriter> CreateArchiveAsync(Stream destination, bool leaveOpen = false, CancellationToken cancellationToken = default);

    Task<IArchiveReader> OpenArchiveAsync(Stream source, bool leaveOpen = false, CancellationToken cancellationToken = default);
}
