using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Models;
using System.IO.Compression;

namespace DeepSigma.Compression.Archives.Zip;

internal sealed class ZipArchiveReader : IRandomAccessArchiveReader
{
    private readonly ZipArchive _archive;
    private IEnumerator<ZipArchiveEntry>? _enumerator;

    public ZipArchiveReader(ZipArchive archive)
    {
        _archive = archive;
    }

    public IEnumerable<string> Entries =>
        _archive.Entries.Select(x => x.FullName);

    public ArchiveEntry? GetNextEntry()
    {
        var entry = MoveNext();

        if (entry is null)
            return null;

        bool isDirectory = IsDirectory(entry);

        return ConvertEntry(
            entry,
            isDirectory,
            isDirectory ? null : entry.Open());
    }

    public async ValueTask<ArchiveEntry?> GetNextEntryAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var entry = MoveNext();

        if (entry is null)
            return null;

        bool isDirectory = IsDirectory(entry);

        return ConvertEntry(
            entry,
            isDirectory,
            isDirectory
                ? null
                : await entry.OpenAsync(cancellationToken));
    }

    public Stream OpenEntry(string name)
    {
        return GetEntry(name).Open();
    }

    public async Task<Stream> OpenEntryAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await GetEntry(name)
            .OpenAsync(cancellationToken);
    }

    private ZipArchiveEntry? MoveNext()
    {
        _enumerator ??= _archive.Entries.GetEnumerator();

        return _enumerator.MoveNext()
            ? _enumerator.Current
            : null;
    }

    private static bool IsDirectory(ZipArchiveEntry entry)
    {
        return entry.FullName.EndsWith('/') &&
               entry.Length == 0;
    }

    private static ArchiveEntry ConvertEntry(
        ZipArchiveEntry entry,
        bool isDirectory,
        Stream? dataStream)
    {
        return new ArchiveEntry(
            Name: entry.FullName,
            Length: entry.Length,
            DataStream: dataStream,
            IsDirectory: isDirectory,
            LastModified: entry.LastWriteTime);
    }

    private ZipArchiveEntry GetEntry(string name)
    {
        return _archive.GetEntry(name)
            ?? throw new FileNotFoundException(
                $"Archive entry '{name}' was not found.");
    }

    public void Dispose()
    {
        _enumerator?.Dispose();
        _archive.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        _enumerator?.Dispose();
        return _archive.DisposeAsync();
    }
}
