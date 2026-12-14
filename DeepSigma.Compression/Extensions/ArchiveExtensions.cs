using DeepSigma.Compression.Abstraction;

namespace DeepSigma.Compression.Extensions;

/// <summary>
/// Convenience helpers over <see cref="IArchiveWriter"/> for adding entries from
/// in-memory byte arrays and from files on disk.
/// </summary>
public static class ArchiveExtensions
{
    /// <summary>
    /// Adds an entry whose contents are the given byte array.
    /// </summary>
    /// <param name="archive">The archive writer.</param>
    /// <param name="name">The entry name (path) within the archive.</param>
    /// <param name="data">The entry's contents.</param>
    /// <param name="lastModified">The entry's last-modified time to record, or <c>null</c> for the format default.</param>
    public static void AddEntry(this IArchiveWriter archive, string name, byte[] data, DateTimeOffset? lastModified = null)
    {
        using var source = new MemoryStream(data);

        archive.AddEntry(name, source, lastModified);
    }

    /// <summary>
    /// Adds a file from disk as an entry, recording the file's last-write time.
    /// </summary>
    /// <param name="archive">The archive writer.</param>
    /// <param name="path">The path of the file to add.</param>
    /// <param name="entryName">
    /// The entry name to use within the archive. Defaults to the file name of <paramref name="path"/>.
    /// </param>
    public static void AddFile(this IArchiveWriter archive, string path, string? entryName = null)
    {
        using var source = File.OpenRead(path);

        archive.AddEntry(
            entryName ?? Path.GetFileName(path),
            source,
            File.GetLastWriteTime(path));
    }

    /// <summary>
    /// Asynchronously adds a file from disk as an entry, recording the file's last-write time.
    /// </summary>
    /// <param name="archive">The archive writer.</param>
    /// <param name="path">The path of the file to add.</param>
    /// <param name="entryName">
    /// The entry name to use within the archive. Defaults to the file name of <paramref name="path"/>.
    /// </param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    public static async Task AddFileAsync(this IArchiveWriter archive, string path, string? entryName = null, CancellationToken cancellationToken = default)
    {
        await using var source = File.OpenRead(path);

        await archive.AddEntryAsync(
            entryName ?? Path.GetFileName(path),
            source,
            File.GetLastWriteTime(path),
            cancellationToken);
    }
}
