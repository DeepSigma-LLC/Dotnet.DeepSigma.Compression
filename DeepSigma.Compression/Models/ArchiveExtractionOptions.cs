
namespace DeepSigma.Compression.Models;

public sealed record ArchiveExtractionOptions(
    bool OverwriteFiles = false, 
    long MaxExtractedBytes = long.MaxValue, 
    int MaxEntries = int.MaxValue);