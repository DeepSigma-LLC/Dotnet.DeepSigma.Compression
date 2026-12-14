using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Archives;
using DeepSigma.Compression.Archives.Tar;
using DeepSigma.Compression.Archives.Zip;
using DeepSigma.Compression.Providers;

namespace DeepSigma.Compression.Test.TestHelpers;

/// <summary>
/// Factories that map a test key to a concrete provider, so tests can be
/// parameterized with xunit's serializable <c>[InlineData]</c> keys.
/// </summary>
internal static class ProviderFactory
{
    public static ICompressionProvider CreateCompression(string algorithm)
    {
        return algorithm switch
        {
            "gzip" => new GZipCompressionProvider(),
            "brotli" => new BrotliCompressionProvider(),
            "zstd" => new ZstandardCompressionProvider(),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, null)
        };
    }

    public static IArchiveProvider CreateArchive(string format)
    {
        return format switch
        {
            "tar" => new TarArchiveProvider(),
            "zip" => new ZipArchiveProvider(),
            "tar.gzip" => new CompressedArchiveProvider(
                new TarArchiveProvider(), new GZipCompressionProvider()),
            "tar.brotli" => new CompressedArchiveProvider(
                new TarArchiveProvider(), new BrotliCompressionProvider()),
            "tar.zstd" => new CompressedArchiveProvider(
                new TarArchiveProvider(), new ZstandardCompressionProvider()),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
        };
    }
}
