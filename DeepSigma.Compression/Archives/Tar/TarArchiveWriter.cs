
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

    public void AddEntry(string name, Stream source, DateTimeOffset? lastModified = null)
    {
        var entry = CreateFileEntry(name, source, lastModified);

        _writer.WriteEntry(entry);
    }

    public Task AddEntryAsync(string name, Stream source, DateTimeOffset? lastModified = null, CancellationToken cancellationToken = default)
    {
        var entry = CreateFileEntry(name, source, lastModified);

        return _writer.WriteEntryAsync(
            entry,
            cancellationToken);
    }

    private static TarEntry CreateFileEntry(string name, Stream source, DateTimeOffset? lastModified)
    {
        var entry = new PaxTarEntry(
            TarEntryType.RegularFile,
            name)
        {
            DataStream = source
        };

        if (lastModified is { } modified)
        {
            entry.ModificationTime = modified;
        }

        return entry;
    }

    public void AddDirectory(string name, DateTimeOffset? lastModified = null)
    {
        _writer.WriteEntry(CreateDirectoryEntry(name, lastModified));
    }

    public Task AddDirectoryAsync(
        string name,
        DateTimeOffset? lastModified = null,
        CancellationToken cancellationToken = default)
    {
        return _writer.WriteEntryAsync(
            CreateDirectoryEntry(name, lastModified),
            cancellationToken);
    }

    private static TarEntry CreateDirectoryEntry(string name, DateTimeOffset? lastModified)
    {
        var entry = new PaxTarEntry(
            TarEntryType.Directory,
            name.TrimEnd('/') + "/");

        if (lastModified is { } modified)
        {
            entry.ModificationTime = modified;
        }

        return entry;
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
