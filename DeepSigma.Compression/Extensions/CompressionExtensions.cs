using DeepSigma.Compression.Abstraction;

namespace DeepSigma.Compression.Extensions;

/// <summary>
/// Convenience helpers over <see cref="ICompressionProvider"/> for compressing and
/// decompressing byte arrays and whole streams.
/// </summary>
public static class CompressionExtensions
{
    /// <summary>
    /// Compresses a byte array and returns the compressed bytes.
    /// </summary>
    /// <param name="provider">The compression provider.</param>
    /// <param name="data">The data to compress.</param>
    /// <returns>The compressed bytes.</returns>
    public static byte[] Compress(this ICompressionProvider provider, byte[] data)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(data);

        using var destination = new MemoryStream();

        using (var compression =
            provider.CreateCompressionStream(destination, leaveOpen: true))
        {
            compression.Write(data, 0, data.Length);
        }

        return destination.ToArray();
    }

    /// <summary>
    /// Decompresses a byte array previously produced by <see cref="Compress(ICompressionProvider, byte[])"/>.
    /// </summary>
    /// <param name="provider">The compression provider.</param>
    /// <param name="data">The compressed data.</param>
    /// <returns>The original, decompressed bytes.</returns>
    public static byte[] Decompress(this ICompressionProvider provider, byte[] data)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(data);

        using var source = new MemoryStream(data);

        using var decompression =
            provider.CreateDecompressionStream(source, leaveOpen: true);

        using var destination = new MemoryStream();

        decompression.CopyTo(destination);

        return destination.ToArray();
    }

    /// <summary>
    /// Compresses the entire <paramref name="source"/> stream into <paramref name="destination"/>.
    /// </summary>
    /// <param name="provider">The compression provider.</param>
    /// <param name="source">The stream to read uncompressed data from.</param>
    /// <param name="destination">The stream to write compressed data to. Left open.</param>
    public static void Compress(this ICompressionProvider provider, Stream source, Stream destination)
    {
        using var compression =
            provider.CreateCompressionStream(
                destination, leaveOpen: true);

        source.CopyTo(compression);
    }

    /// <summary>
    /// Decompresses the entire <paramref name="source"/> stream into <paramref name="destination"/>.
    /// </summary>
    /// <param name="provider">The compression provider.</param>
    /// <param name="source">The stream to read compressed data from.</param>
    /// <param name="destination">The stream to write decompressed data to. Left open.</param>
    public static void Decompress(this ICompressionProvider provider, Stream source, Stream destination)
    {
        using var decompression =
            provider.CreateDecompressionStream(
                source, leaveOpen: true);

        decompression.CopyTo(destination);
    }

    /// <summary>
    /// Asynchronously compresses the entire <paramref name="source"/> stream into <paramref name="destination"/>.
    /// </summary>
    /// <param name="provider">The compression provider.</param>
    /// <param name="source">The stream to read uncompressed data from.</param>
    /// <param name="destination">The stream to write compressed data to. Left open.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    public static async Task CompressAsync(this ICompressionProvider provider, Stream source, Stream destination, CancellationToken cancellationToken = default)
    {
        await using var compression =
            provider.CreateCompressionStream(
                destination, leaveOpen: true);

        await source.CopyToAsync(
            compression, cancellationToken);
    }

    /// <summary>
    /// Asynchronously decompresses the entire <paramref name="source"/> stream into <paramref name="destination"/>.
    /// </summary>
    /// <param name="provider">The compression provider.</param>
    /// <param name="source">The stream to read compressed data from.</param>
    /// <param name="destination">The stream to write decompressed data to. Left open.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    public static async Task DecompressAsync(this ICompressionProvider provider, Stream source, Stream destination, CancellationToken cancellationToken = default)
    {
        await using var decompression =
            provider.CreateDecompressionStream(
                source, leaveOpen: true);

        await decompression.CopyToAsync(
            destination, cancellationToken);
    }
}
