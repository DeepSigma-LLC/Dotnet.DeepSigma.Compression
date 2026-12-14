using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Providers;

/// <summary>
/// An <see cref="ICompressionProvider"/> backed by the GZip algorithm.
/// </summary>
public sealed class GZipCompressionProvider : ICompressionProvider
{
    private readonly CompressionLevel _level;

    /// <inheritdoc />
    public string Algorithm => "gzip";

    /// <summary>
    /// Creates a new <see cref="GZipCompressionProvider"/>.
    /// </summary>
    /// <param name="level">The compression level to use when compressing. Defaults to <see cref="CompressionLevel.Optimal"/>.</param>
    public GZipCompressionProvider(
        CompressionLevel level = CompressionLevel.Optimal)
    {
        _level = level;
    }

    /// <inheritdoc />
    public Stream CreateCompressionStream(
        Stream destination,
        bool leaveOpen = false)
    {
        return new GZipStream(
            destination,
            _level,
            leaveOpen);
    }

    /// <inheritdoc />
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
