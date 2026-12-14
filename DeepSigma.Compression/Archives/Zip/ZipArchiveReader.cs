using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Archives.Zip;

internal sealed class ZipArchiveReader: IArchiveReader
{
    private readonly ZipArchive _archive;

    public ZipArchiveReader(ZipArchive archive)
    {
        _archive = archive;
    }

    public IEnumerable<string> Entries =>
        _archive.Entries.Select(x => x.FullName);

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

    private ZipArchiveEntry GetEntry(string name)
    {
        return _archive.GetEntry(name)
            ?? throw new FileNotFoundException(
                $"Archive entry '{name}' was not found.");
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