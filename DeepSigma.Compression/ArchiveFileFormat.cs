namespace DeepSigma.Compression;

/// <summary>
/// The archive formats recognized by <see cref="Archive"/> extension-based detection.
/// </summary>
public enum ArchiveFileFormat
{
    /// <summary>An uncompressed tar archive (<c>.tar</c>).</summary>
    Tar,

    /// <summary>A zip archive (<c>.zip</c>).</summary>
    Zip,

    /// <summary>A GZip-compressed tar archive (<c>.tar.gz</c>, <c>.tgz</c>).</summary>
    TarGZip,

    /// <summary>A Brotli-compressed tar archive (<c>.tar.br</c>).</summary>
    TarBrotli,

    /// <summary>A Zstandard-compressed tar archive (<c>.tar.zst</c>, <c>.tzst</c>).</summary>
    TarZstandard
}
