namespace DeepSigma.Compression.Models;

public sealed record ArchiveEntry(
    string Name,
    long Length,
    Stream? DataStream,
    bool IsDirectory,
    DateTimeOffset LastModified);