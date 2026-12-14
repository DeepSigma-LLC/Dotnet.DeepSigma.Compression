namespace DeepSigma.Compression.Abstraction;

public interface IStreamingArchiveWriter: IArchiveWriter
{
    Stream CreateEntry(string name);

    Task<Stream> CreateEntryAsync(string name, CancellationToken cancellationToken = default);
}