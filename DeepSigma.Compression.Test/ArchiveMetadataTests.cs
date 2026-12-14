using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Archives;
using DeepSigma.Compression.Archives.Tar;
using DeepSigma.Compression.Archives.Zip;
using DeepSigma.Compression.Extensions;
using DeepSigma.Compression.Models;
using DeepSigma.Compression.Providers;
using DeepSigma.Compression.Test.TestHelpers;
using Xunit;

namespace DeepSigma.Compression.Test;

public sealed class ArchiveMetadataTests
{
    [Theory]
    [InlineData("tar")]
    [InlineData("zip")]
    [InlineData("tar.zstd")]
    public void CreateFromDirectory_PreservesFileLastModified(string format)
    {
        IArchiveProvider provider = ProviderFactory.CreateArchive(format);

        // Whole-second value: zip stores DOS time at two-second resolution.
        var expected = new DateTime(2021, 6, 15, 8, 30, 20, DateTimeKind.Utc);

        using var source = new TempDirectory();
        string file = source.Combine("a.txt");
        File.WriteAllText(file, "alpha");
        File.SetLastWriteTimeUtc(file, expected);

        using var archiveStream = new MemoryStream();
        provider.CreateFromDirectory(source.Path, archiveStream, leaveOpen: true);

        archiveStream.Position = 0;

        using var destination = new TempDirectory();
        provider.ExtractToDirectory(archiveStream, destination.Path);

        DateTime actual = File.GetLastWriteTimeUtc(destination.Combine("a.txt"));

        Assert.True(
            Math.Abs((actual - expected).TotalSeconds) <= 2,
            $"Expected ~{expected:O} but got {actual:O}.");
    }

    [Fact]
    public void AddEntry_RecordsLastModified_ReadBack()
    {
        var provider = new TarArchiveProvider();
        var expected = new DateTimeOffset(2019, 1, 2, 3, 4, 5, TimeSpan.Zero);

        using var stream = new MemoryStream();

        using (IArchiveWriter writer = provider.CreateArchive(stream, leaveOpen: true))
        {
            writer.AddEntry("a.txt", "alpha"u8.ToArray(), expected);
        }

        stream.Position = 0;

        using var reader = provider.OpenArchive(stream, leaveOpen: true);
        ArchiveEntry? entry = reader.GetNextEntry();

        Assert.NotNull(entry);
        Assert.Equal(expected, entry!.LastModified);
    }

    [Fact]
    public void CompressedArchiveProvider_RejectsZip()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => new CompressedArchiveProvider(
                new ZipArchiveProvider(),
                new GZipCompressionProvider()));

        Assert.Equal("archive", ex.ParamName);
    }

    [Fact]
    public void CompressedArchiveProvider_AllowsTar()
    {
        // Composing compression over a streaming format (tar) is supported.
        var provider = new CompressedArchiveProvider(
            new TarArchiveProvider(),
            new GZipCompressionProvider());

        Assert.Equal("tar.gzip", provider.Format);
    }
}
