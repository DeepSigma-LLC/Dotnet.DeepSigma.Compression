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

    public void AddEntry(string name, Stream source)
    {
        using var entry = CreateEntry(name);

        source.CopyTo(entry);
    }

    public async Task AddEntryAsync(
        string name,
        Stream source,
        CancellationToken cancellationToken = default)
    {
        var entry = await CreateEntryAsync(
            name,
            cancellationToken);

        await using (entry)
        {
            await source.CopyToAsync(
                entry,
                cancellationToken);
        }
    }

    public Stream CreateEntry(string name)
    {
        var entry = _archive.CreateEntry(name, _level);

        return entry.Open();
    }

    public async Task<Stream> CreateEntryAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var entry = _archive.CreateEntry(name, _level);

        return await entry.OpenAsync(cancellationToken);
    }


    public void AddDirectory(string name)
    {
        name = name.TrimEnd('/') + "/";

        _archive.CreateEntry(
            name,
            CompressionLevel.NoCompression);
    }

    public Task AddDirectoryAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        AddDirectory(name);

        return Task.CompletedTask;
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