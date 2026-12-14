using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Archives.Zip;

internal sealed class ZipArchiveWriter: IStreamingArchiveWriter
{
    private readonly ZipArchive _archive;
    private readonly CompressionLevel _level;

    public ZipArchiveWriter(
        ZipArchive archive,
        CompressionLevel level)
    {
        _archive = archive;
        _level = level;
    }

    public void AddEntry(string name, Stream source, DateTimeOffset? lastModified = null)
    {
        var entry = CreateZipEntry(name, _level, lastModified);

        using var stream = entry.Open();

        source.CopyTo(stream);
    }

    public async Task AddEntryAsync(
        string name,
        Stream source,
        DateTimeOffset? lastModified = null,
        CancellationToken cancellationToken = default)
    {
        var entry = CreateZipEntry(name, _level, lastModified);

        var stream = await entry.OpenAsync(cancellationToken);

        await using (stream)
        {
            await source.CopyToAsync(stream, cancellationToken);
        }
    }

    public Stream CreateEntry(string name)
    {
        return _archive.CreateEntry(name, _level).Open();
    }

    public async Task<Stream> CreateEntryAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return await _archive.CreateEntry(name, _level)
            .OpenAsync(cancellationToken);
    }

    public void AddDirectory(string name, DateTimeOffset? lastModified = null)
    {
        CreateZipEntry(
            name.TrimEnd('/') + "/",
            CompressionLevel.NoCompression,
            lastModified);
    }

    public Task AddDirectoryAsync(
        string name,
        DateTimeOffset? lastModified = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        AddDirectory(name, lastModified);

        return Task.CompletedTask;
    }

    private ZipArchiveEntry CreateZipEntry(
        string name,
        CompressionLevel level,
        DateTimeOffset? lastModified)
    {
        var entry = _archive.CreateEntry(name, level);

        if (lastModified is { } modified)
        {
            entry.LastWriteTime = modified;
        }

        return entry;
    }

    public void Dispose()
    {
        _archive.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _archive.DisposeAsync();
    }
}
