namespace DeepSigma.Compression;

/// <summary>
/// Base type for errors raised while reading or extracting an archive. Catch this to
/// handle any archive failure, or a more specific subtype to distinguish a hostile
/// archive (<see cref="ArchiveSecurityException"/>) or a tripped safety limit
/// (<see cref="ArchiveLimitExceededException"/>) from merely corrupt data.
/// </summary>
public class ArchiveException : Exception
{
    /// <summary>Creates a new <see cref="ArchiveException"/>.</summary>
    /// <param name="message">The error message.</param>
    public ArchiveException(string message)
        : base(message)
    {
    }

    /// <summary>Creates a new <see cref="ArchiveException"/>.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The underlying cause.</param>
    public ArchiveException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Thrown when an archive entry would do something unsafe during extraction — for
/// example escaping the destination directory (zip-slip), using an absolute or
/// rooted path, or using a reserved filename.
/// </summary>
public sealed class ArchiveSecurityException : ArchiveException
{
    /// <summary>The offending entry name, when known.</summary>
    public string? EntryName { get; }

    /// <summary>Creates a new <see cref="ArchiveSecurityException"/>.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="entryName">The offending entry name, when known.</param>
    public ArchiveSecurityException(string message, string? entryName = null)
        : base(message)
    {
        EntryName = entryName;
    }
}

/// <summary>
/// Identifies which extraction safety limit was exceeded.
/// </summary>
public enum ArchiveLimit
{
    /// <summary>The maximum number of entries (<see cref="Models.ArchiveExtractionOptions.MaxEntries"/>).</summary>
    EntryCount,

    /// <summary>The maximum total extracted size (<see cref="Models.ArchiveExtractionOptions.MaxExtractedBytes"/>).</summary>
    ExtractedBytes
}

/// <summary>
/// Thrown when extraction exceeds one of the safety limits configured on
/// <see cref="Models.ArchiveExtractionOptions"/> (a decompression-bomb guard).
/// </summary>
public sealed class ArchiveLimitExceededException : ArchiveException
{
    /// <summary>The limit that was exceeded.</summary>
    public ArchiveLimit Limit { get; }

    /// <summary>Creates a new <see cref="ArchiveLimitExceededException"/>.</summary>
    /// <param name="limit">The limit that was exceeded.</param>
    /// <param name="message">The error message.</param>
    public ArchiveLimitExceededException(ArchiveLimit limit, string message)
        : base(message)
    {
        Limit = limit;
    }
}
