using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Providers;

public sealed class BrotliCompressionProvider
    : ICompressionProvider
{
    private readonly CompressionLevel _level;

    public string Algorithm => "brotli";

    public BrotliCompressionProvider(
        CompressionLevel level = CompressionLevel.Optimal)
    {
        _level = level;
    }

    public Stream CreateCompressionStream(
        Stream destination,
        bool leaveOpen = false)
    {
        return new BrotliStream(
            destination,
            _level,
            leaveOpen);
    }

    public Stream CreateDecompressionStream(
        Stream source,
        bool leaveOpen = false)
    {
        return new BrotliStream(
            source,
            CompressionMode.Decompress,
            leaveOpen);
    }
}