using DeepSigma.Compression.Abstraction;

namespace DeepSigma.Compression.Extensions;

public static class CompressionExtensions
{
    // Synchronous compression
    public static void Compress(this ICompressionProvider provider, Stream source,Stream destination)
    {
        using var compression =
            provider.CreateCompressionStream(
                destination, leaveOpen: true);

        source.CopyTo(compression);
    }

    // Synchronous decompression
    public static void Decompress(this ICompressionProvider provider, Stream source,Stream destination)
    {
        using var decompression =
            provider.CreateDecompressionStream(
                source, leaveOpen: true);

        decompression.CopyTo(destination);
    }

    // Asynchronous compression
    public static async Task CompressAsync(this ICompressionProvider provider, Stream source, Stream destination, CancellationToken cancellationToken = default)
    {
        await using var compression =
            provider.CreateCompressionStream(
                destination, leaveOpen: true);

        await source.CopyToAsync(
            compression, cancellationToken);
    }

    // Asynchronous decompression
    public static async Task DecompressAsync( this ICompressionProvider provider, Stream source, Stream destination, CancellationToken cancellationToken = default)
    {
        await using var decompression =
            provider.CreateDecompressionStream(
                source, leaveOpen: true);

        await decompression.CopyToAsync(
            destination, cancellationToken);
    }
}