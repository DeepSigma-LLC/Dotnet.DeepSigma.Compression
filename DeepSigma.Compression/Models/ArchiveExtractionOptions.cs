namespace DeepSigma.Compression.Models;

/// <summary>
/// Options controlling how an archive is extracted to disk, including the
/// safety limits used to guard against decompression bombs.
/// </summary>
/// <param name="OverwriteFiles">
/// <c>true</c> to overwrite existing files; <c>false</c> to throw if a target file
/// already exists. Defaults to <c>false</c>.
/// </param>
/// <param name="MaxExtractedBytes">
/// The maximum total number of bytes that may be written during extraction.
/// Defaults to <see cref="long.MaxValue"/> (no limit).
/// </param>
/// <param name="MaxEntries">
/// The maximum number of entries that may be extracted. Defaults to
/// <see cref="int.MaxValue"/> (no limit).
/// </param>
public sealed record ArchiveExtractionOptions(
    bool OverwriteFiles = false,
    long MaxExtractedBytes = long.MaxValue,
    int MaxEntries = int.MaxValue);
