namespace DeepSigma.Compression.Models;

/// <summary>
/// A format-independent description of a single archive entry returned while reading.
/// </summary>
/// <param name="Name">The entry name (path) within the archive.</param>
/// <param name="Length">The uncompressed length of the entry's data, in bytes.</param>
/// <param name="DataStream">
/// A read stream over the entry's data, or <c>null</c> for directory entries.
/// The reader owns this stream: it is valid only until the next entry is read or
/// the reader is disposed, after which the reader disposes it. Copy the data if you
/// need it to outlive that. This lifetime is the same for every archive format.
/// </param>
/// <param name="IsDirectory"><c>true</c> if the entry represents a directory.</param>
/// <param name="LastModified">The entry's last modification time.</param>
public sealed record ArchiveEntry(
    string Name,
    long Length,
    Stream? DataStream,
    bool IsDirectory,
    DateTimeOffset LastModified);
