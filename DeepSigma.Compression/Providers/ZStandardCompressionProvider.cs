using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Providers;

/// <summary>
/// An <see cref="ICompressionProvider"/> backed by the Zstandard (zstd) algorithm.
/// </summary>
public sealed class ZstandardCompressionProvider : ICompressionProvider
{
    /// <inheritdoc />
    public string Algorithm => "zstd";

    /// <summary>
    /// The compression quality (level). Higher values compress more at the cost of speed.
    /// </summary>
    public int Quality { get; }

    /// <summary>
    /// Whether a content checksum is appended to the compressed output.
    /// </summary>
    public bool AppendChecksum { get; }

    /// <summary>
    /// Creates a new <see cref="ZstandardCompressionProvider"/>.
    /// </summary>
    /// <param name="quality">The compression quality (level). Defaults to <c>3</c>.</param>
    /// <param name="appendChecksum">Whether to append a content checksum. Defaults to <c>true</c>.</param>
    public ZstandardCompressionProvider(int quality = 3, bool appendChecksum = true)
    {
        Quality = quality;
        AppendChecksum = appendChecksum;
    }

    /// <inheritdoc />
    public Stream CreateCompressionStream(Stream destination, bool leaveOpen = false)
    {
        var options = new ZstandardCompressionOptions
        {
            Quality = Quality,
            AppendChecksum = AppendChecksum
        };

        return new ZstandardStream(
            destination,
            options,
            leaveOpen);
    }

    /// <inheritdoc />
    public Stream CreateDecompressionStream(Stream source, bool leaveOpen = false)
    {
        return new ZstandardStream(
            source,
            CompressionMode.Decompress,
            leaveOpen);
    }
}
