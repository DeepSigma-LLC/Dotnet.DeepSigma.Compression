using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Providers;

public sealed class GZipCompressionProvider
    : ICompressionProvider
{
    private readonly CompressionLevel _level;

    public string Algorithm => "gzip";

    public GZipCompressionProvider(
        CompressionLevel level = CompressionLevel.Optimal)
    {
        _level = level;
    }

    public Stream CreateCompressionStream(
        Stream destination,
        bool leaveOpen = false)
    {
        return new GZipStream(
            destination,
            _level,
            leaveOpen);
    }

    public Stream CreateDecompressionStream(
        Stream source,
        bool leaveOpen = false)
    {
        return new GZipStream(
            source,
            CompressionMode.Decompress,
            leaveOpen);
    }
}
