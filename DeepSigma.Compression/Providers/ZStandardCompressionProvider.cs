using DeepSigma.Compression.Abstraction;
using System.IO.Compression;

namespace DeepSigma.Compression.Providers;


public sealed class ZstandardCompressionProvider: ICompressionProvider
{
    public string Algorithm => "z-standard";

    public int Quality { get; }

    public bool AppendChecksum { get; }

    public ZstandardCompressionProvider(int quality = 3, bool appendChecksum = true)
    {
        Quality = quality;
        AppendChecksum = appendChecksum;
    }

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

    public Stream CreateDecompressionStream(Stream source, bool leaveOpen = false)
    {
        return new ZstandardStream(
            source,
            CompressionMode.Decompress,
            leaveOpen);
    }
}