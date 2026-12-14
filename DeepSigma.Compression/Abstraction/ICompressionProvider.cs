namespace DeepSigma.Compression.Abstraction;

/// <summary>
/// Abstraction over a stream compression algorithm. Implementations wrap a
/// destination or source stream so that callers can compress and decompress
/// without depending on a specific algorithm.
/// </summary>
public interface ICompressionProvider
{
    /// <summary>
    /// The short name of the underlying algorithm (for example <c>"gzip"</c>, <c>"brotli"</c>, or <c>"zstd"</c>).
    /// </summary>
    string Algorithm { get; }

    /// <summary>
    /// Wraps <paramref name="destination"/> in a stream that compresses everything written to it.
    /// </summary>
    /// <param name="destination">The stream that receives the compressed bytes.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="destination"/> open after the returned stream is disposed.</param>
    /// <returns>A write stream that compresses into <paramref name="destination"/>.</returns>
    Stream CreateCompressionStream(Stream destination, bool leaveOpen = false);

    /// <summary>
    /// Wraps <paramref name="source"/> in a stream that decompresses everything read from it.
    /// </summary>
    /// <param name="source">The stream containing compressed bytes.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="source"/> open after the returned stream is disposed.</param>
    /// <returns>A read stream that decompresses from <paramref name="source"/>.</returns>
    Stream CreateDecompressionStream(Stream source, bool leaveOpen = false);
}
