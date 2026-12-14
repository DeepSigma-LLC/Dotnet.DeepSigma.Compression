namespace DeepSigma.Compression.Abstraction;

public interface IRandomAccessArchiveReader : IArchiveReader
{
    IEnumerable<string> Entries { get; }

    Stream OpenEntry(string name);

    Task<Stream> OpenEntryAsync(
        string name,
        CancellationToken cancellationToken = default);
}