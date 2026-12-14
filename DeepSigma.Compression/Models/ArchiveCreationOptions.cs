namespace DeepSigma.Compression.Models;

/// <summary>
/// Options controlling how a directory is packed into an archive.
/// </summary>
/// <param name="IncludeBaseDirectory">
/// <c>true</c> to include the source directory's own name as a top-level prefix
/// on every entry. Defaults to <c>false</c>.
/// </param>
/// <param name="IncludeEmptyDirectories">
/// <c>true</c> to write explicit entries for empty directories. Defaults to <c>true</c>.
/// </param>
public sealed record ArchiveCreationOptions(
    bool IncludeBaseDirectory = false,
    bool IncludeEmptyDirectories = true);
