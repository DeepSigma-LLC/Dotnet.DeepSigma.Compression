using DeepSigma.Compression.Abstraction;

namespace DeepSigma.Compression.Extensions;

public static class ArchiveExtensions
{
    public static void AddEntry(this IArchiveWriter archive, string name, byte[] data)
    {
        using var source = new MemoryStream(data);

        archive.AddEntry(name, source);
    }

    public static void AddFile(this IArchiveWriter archive, string path, string? entryName = null)
    {
        using var source = File.OpenRead(path);

        archive.AddEntry(
            entryName ?? Path.GetFileName(path),
            source);
    }

    public static async Task AddFileAsync(this IArchiveWriter archive, string path, string? entryName = null, CancellationToken cancellationToken = default)
    {
        await using var source = File.OpenRead(path);

        await archive.AddEntryAsync(
            entryName ?? Path.GetFileName(path),
            source,
            cancellationToken);
    }
}