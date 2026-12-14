using DeepSigma.Compression.Models;

namespace DeepSigma.Compression.Abstraction;

public interface IArchiveReader  : IDisposable, IAsyncDisposable
{
    ArchiveEntry? GetNextEntry();

    ValueTask<ArchiveEntry?> GetNextEntryAsync(
        CancellationToken cancellationToken = default);
}