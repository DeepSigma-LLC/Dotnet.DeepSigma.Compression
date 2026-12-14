
using DeepSigma.Compression.Abstraction;
using System.Formats.Tar;

namespace DeepSigma.Compression.Archives.Tar;

internal sealed class TarArchiveWriter: IArchiveWriter
{
    private readonly TarWriter _writer;

    public TarArchiveWriter(TarWriter writer)
    {
        _writer = writer;
    }

    public void AddEntry(string name, Stream source)
    {
        var entry = CreateEntry(name, source);

        _writer.WriteEntry(entry);
    }

    public Task AddEntryAsync(string name, Stream source, CancellationToken cancellationToken = default)
    {
        var entry = CreateEntry(name, source);

        return _writer.WriteEntryAsync(
            entry,
            cancellationToken);
    }

    private static TarEntry CreateEntry(string name, Stream source)
    {
        return new PaxTarEntry(
            TarEntryType.RegularFile,
            name)
        {
            DataStream = source
        };
    }

    public void AddDirectory(string name)
    {
        var entry = new PaxTarEntry(
            TarEntryType.Directory,
            name.TrimEnd('/') + "/");

        _writer.WriteEntry(entry);
    }

    public Task AddDirectoryAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        var entry = new PaxTarEntry(
            TarEntryType.Directory,
            name.TrimEnd('/') + "/");

        return _writer.WriteEntryAsync(
            entry,
            cancellationToken);
    }

    public void Dispose()
    {
        _writer.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _writer.DisposeAsync();
    }
}