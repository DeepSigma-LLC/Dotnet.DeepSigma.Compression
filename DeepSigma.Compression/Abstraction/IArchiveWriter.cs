
namespace DeepSigma.Compression.Abstraction;

public interface IArchiveWriter : IDisposable, IAsyncDisposable
{
    void AddEntry(
        string name,
        Stream source);

    Task AddEntryAsync(
        string name,
        Stream source,
        CancellationToken cancellationToken = default);

    void AddDirectory(string name);

    Task AddDirectoryAsync(
        string name,
        CancellationToken cancellationToken = default);
}
