using System.Text;
using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Extensions;
using DeepSigma.Compression.Models;
using DeepSigma.Compression.Test.TestHelpers;
using Xunit;

namespace DeepSigma.Compression.Test;

public sealed class ArchiveRoundTripTests
{
    [Theory]
    [InlineData("tar")]
    [InlineData("zip")]
    [InlineData("tar.gzip")]
    [InlineData("tar.brotli")]
    [InlineData("tar.zstd")]
    public void CreateFromDirectory_Then_ExtractToDirectory_PreservesTree(string format)
    {
        IArchiveProvider provider = ProviderFactory.CreateArchive(format);

        using var source = new TempDirectory();
        File.WriteAllText(source.Combine("root.txt"), "root-content");
        Directory.CreateDirectory(source.Combine("nested"));
        File.WriteAllText(source.Combine("nested", "child.txt"), "child-content");

        using var archiveStream = new MemoryStream();
        provider.CreateFromDirectory(source.Path, archiveStream, leaveOpen: true);

        archiveStream.Position = 0;

        using var destination = new TempDirectory();
        provider.ExtractToDirectory(archiveStream, destination.Path);

        Assert.Equal(
            "root-content",
            File.ReadAllText(destination.Combine("root.txt")));
        Assert.Equal(
            "child-content",
            File.ReadAllText(destination.Combine("nested", "child.txt")));
    }

    [Theory]
    [InlineData("tar")]
    [InlineData("zip")]
    [InlineData("tar.gzip")]
    [InlineData("tar.zstd")]
    public async Task CreateFromDirectoryAsync_Then_ExtractToDirectoryAsync_PreservesContent(string format)
    {
        CancellationToken ct = TestContext.Current.CancellationToken;

        IArchiveProvider provider = ProviderFactory.CreateArchive(format);

        using var source = new TempDirectory();
        byte[] payload = Encoding.UTF8.GetBytes(
            string.Concat(Enumerable.Repeat("payload-", 10_000)));
        await File.WriteAllBytesAsync(source.Combine("big.bin"), payload, ct);

        using var archiveStream = new MemoryStream();
        await provider.CreateFromDirectoryAsync(
            source.Path, archiveStream, leaveOpen: true, cancellationToken: ct);

        archiveStream.Position = 0;

        using var destination = new TempDirectory();
        await provider.ExtractToDirectoryAsync(
            archiveStream, destination.Path, cancellationToken: ct);

        byte[] extracted = await File.ReadAllBytesAsync(destination.Combine("big.bin"), ct);
        Assert.Equal(payload, extracted);
    }

    [Theory]
    [InlineData("tar")]
    [InlineData("zip")]
    public void CreateFromDirectory_ToFilePath_Then_ExtractFromFilePath_RoundTrips(string format)
    {
        IArchiveProvider provider = ProviderFactory.CreateArchive(format);

        using var source = new TempDirectory();
        File.WriteAllText(source.Combine("a.txt"), "alpha");

        // Archive destination must be OUTSIDE the source directory.
        using var workspace = new TempDirectory();
        string archivePath = workspace.Combine("archive.bin");

        provider.CreateFromDirectory(source.Path, archivePath);
        Assert.True(File.Exists(archivePath));

        using var destination = new TempDirectory();
        provider.ExtractToDirectory(archivePath, destination.Path);

        Assert.Equal("alpha", File.ReadAllText(destination.Combine("a.txt")));
    }

    [Theory]
    [InlineData("tar")]
    [InlineData("zip")]
    public void CreateFromDirectory_WithIncludeBaseDirectory_PrefixesEntries(string format)
    {
        IArchiveProvider provider = ProviderFactory.CreateArchive(format);

        using var source = new TempDirectory();
        File.WriteAllText(source.Combine("a.txt"), "alpha");
        string baseName = new DirectoryInfo(source.Path).Name;

        using var archiveStream = new MemoryStream();
        provider.CreateFromDirectory(
            source.Path,
            archiveStream,
            new ArchiveCreationOptions(IncludeBaseDirectory: true),
            leaveOpen: true);

        archiveStream.Position = 0;

        using var destination = new TempDirectory();
        provider.ExtractToDirectory(archiveStream, destination.Path);

        Assert.Equal(
            "alpha",
            File.ReadAllText(destination.Combine(baseName, "a.txt")));
    }
}
