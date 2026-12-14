using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Models;
using System.Formats.Tar;

namespace DeepSigma.Compression.Archives.Tar;

internal sealed class TarArchiveReader : IArchiveReader
{
    private readonly TarReader _reader;

    public TarArchiveReader(TarReader reader)
    {
        _reader = reader;
    }

    public ArchiveEntry? GetNextEntry()
    {
        var entry = _reader.GetNextEntry(
            copyData: false);

        return ConvertEntry(entry);
    }

    public async ValueTask<ArchiveEntry?> GetNextEntryAsync(
        CancellationToken cancellationToken = default)
    {
        var entry = await _reader.GetNextEntryAsync(
            copyData: false,
            cancellationToken: cancellationToken);

        return ConvertEntry(entry);
    }

    private static ArchiveEntry? ConvertEntry(
        TarEntry? entry)
    {
        if (entry is null)
            return null;

        return new ArchiveEntry(
            Name: entry.Name,
            Length: entry.Length,
            DataStream: entry.DataStream,
            IsDirectory:
                entry.EntryType == TarEntryType.Directory,
            LastModified: entry.ModificationTime);
    }

    public void Dispose()
    {
        _reader.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _reader.DisposeAsync();
    }
}