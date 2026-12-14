
namespace DeepSigma.Compression.Models;

public sealed record ArchiveCreationOptions(
    bool IncludeBaseDirectory = false, 
    bool IncludeEmptyDirectories = true);
