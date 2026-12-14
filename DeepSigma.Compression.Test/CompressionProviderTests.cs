using System.Text;
using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Extensions;
using DeepSigma.Compression.Test.TestHelpers;
using Xunit;

namespace DeepSigma.Compression.Test;

public sealed class CompressionProviderTests
{
    [Theory]
    [InlineData("gzip")]
    [InlineData("brotli")]
    [InlineData("zstd")]
    public void Compress_Then_Decompress_RoundTrips(string algorithm)
    {
        ICompressionProvider provider = ProviderFactory.CreateCompression(algorithm);
        byte[] original = DeterministicBytes(200_000);

        using var compressed = new MemoryStream();
        provider.Compress(new MemoryStream(original), compressed);

        compressed.Position = 0;

        using var restored = new MemoryStream();
        provider.Decompress(compressed, restored);

        Assert.Equal(original, restored.ToArray());
    }

    [Theory]
    [InlineData("gzip")]
    [InlineData("brotli")]
    [InlineData("zstd")]
    public async Task CompressAsync_Then_DecompressAsync_RoundTrips(string algorithm)
    {
        CancellationToken ct = TestContext.Current.CancellationToken;

        ICompressionProvider provider = ProviderFactory.CreateCompression(algorithm);
        byte[] original = Encoding.UTF8.GetBytes(
            string.Concat(Enumerable.Repeat("The quick brown fox. ", 5_000)));

        using var compressed = new MemoryStream();
        await provider.CompressAsync(new MemoryStream(original), compressed, ct);

        compressed.Position = 0;

        using var restored = new MemoryStream();
        await provider.DecompressAsync(compressed, restored, ct);

        Assert.Equal(original, restored.ToArray());
    }

    [Theory]
    [InlineData("gzip")]
    [InlineData("brotli")]
    [InlineData("zstd")]
    public void Compress_ByteArray_RoundTrips(string algorithm)
    {
        ICompressionProvider provider = ProviderFactory.CreateCompression(algorithm);
        byte[] original = DeterministicBytes(50_000);

        byte[] compressed = provider.Compress(original);
        byte[] restored = provider.Decompress(compressed);

        Assert.Equal(original, restored);
    }

    [Theory]
    [InlineData("gzip")]
    [InlineData("brotli")]
    [InlineData("zstd")]
    public void Compress_HighlyCompressibleData_ShrinksOutput(string algorithm)
    {
        ICompressionProvider provider = ProviderFactory.CreateCompression(algorithm);
        byte[] original = new byte[100_000]; // all zeros - trivially compressible

        using var compressed = new MemoryStream();
        provider.Compress(new MemoryStream(original), compressed);

        Assert.True(
            compressed.Length < original.Length,
            $"Expected compressed size ({compressed.Length}) < original ({original.Length}).");
    }

    [Theory]
    [InlineData("gzip")]
    [InlineData("brotli")]
    [InlineData("zstd")]
    public void Compress_EmptyInput_RoundTrips(string algorithm)
    {
        ICompressionProvider provider = ProviderFactory.CreateCompression(algorithm);

        using var compressed = new MemoryStream();
        provider.Compress(new MemoryStream([]), compressed);

        compressed.Position = 0;

        using var restored = new MemoryStream();
        provider.Decompress(compressed, restored);

        Assert.Empty(restored.ToArray());
    }

    private static byte[] DeterministicBytes(int count)
    {
        byte[] buffer = new byte[count];
        new Random(12345).NextBytes(buffer);
        return buffer;
    }
}
