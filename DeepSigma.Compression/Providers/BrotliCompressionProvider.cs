using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Providers;

/// <summary>
/// An <see cref="ICompressionProvider"/> backed by the Brotli algorithm.
/// </summary>
public sealed class BrotliCompressionProvider : ICompressionProvider
{
    private readonly CompressionLevel _level;

    /// <inheritdoc />
    public string Algorithm => "brotli";

    /// <summary>
    /// Creates a new <see cref="BrotliCompressionProvider"/>.
    /// </summary>
    /// <param name="level">The compression level to use when compressing. Defaults to <see cref="CompressionLevel.Optimal"/>.</param>
    public BrotliCompressionProvider(
        CompressionLevel level = CompressionLevel.Optimal)
    {
        _level = level;
    }

    /// <inheritdoc />
    public Stream CreateCompressionStream(
        Stream destination,
        bool leaveOpen = false)
    {
        return new BrotliStream(
            destination,
            _level,
            leaveOpen);
    }

    /// <inheritdoc />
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
