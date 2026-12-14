using System.Text;
using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Archives.Tar;
using DeepSigma.Compression.Extensions;
using DeepSigma.Compression.Models;
using DeepSigma.Compression.Test.TestHelpers;
using Xunit;

namespace DeepSigma.Compression.Test;

/// <summary>
/// Verifies the extraction hardening in <c>ArchiveFileSystemExtensions</c>:
/// path-traversal (zip-slip) rejection, absolute-path rejection, and the
/// entry-count / extracted-size limits.
/// </summary>
public sealed class ArchiveSecurityTests
{
    [Theory]
    [InlineData("../evil.txt")]
    [InlineData("../../evil.txt")]
    [InlineData("nested/../../evil.txt")]
    [InlineData("..\\evil.txt")]
    public void Extract_PathTraversalEntry_Throws(string maliciousName)
    {
        var provider = new TarArchiveProvider();
        using var archive = BuildTar((maliciousName, "pwned"));
        using var destination = new TempDirectory();

        var ex = Assert.Throws<ArchiveSecurityException>(
            () => provider.ExtractToDirectory(archive, destination.Path));

        // Subtypes are catchable via the ArchiveException base.
        Assert.IsAssignableFrom<ArchiveException>(ex);
    }

    [Theory]
    [InlineData("/abs.txt")]
    [InlineData("C:/abs.txt")]
    public void Extract_AbsolutePathEntry_Throws(string maliciousName)
    {
        var provider = new TarArchiveProvider();
        using var archive = BuildTar((maliciousName, "pwned"));
        using var destination = new TempDirectory();

        Assert.Throws<ArchiveSecurityException>(
            () => provider.ExtractToDirectory(archive, destination.Path));
    }

    [Fact]
    public void Extract_ExceedingMaxEntries_Throws()
    {
        var provider = new TarArchiveProvider();
        using var archive = BuildTar(
            ("a.txt", "a"),
            ("b.txt", "b"),
            ("c.txt", "c"));
        using var destination = new TempDirectory();

        var options = new ArchiveExtractionOptions(MaxEntries: 2);

        var ex = Assert.Throws<ArchiveLimitExceededException>(
            () => provider.ExtractToDirectory(archive, destination.Path, options));

        Assert.Equal(ArchiveLimit.EntryCount, ex.Limit);
    }

    [Fact]
    public void Extract_ExceedingMaxExtractedBytes_Throws()
    {
        var provider = new TarArchiveProvider();
        using var archive = BuildTar(("big.txt", new string('x', 10_000)));
        using var destination = new TempDirectory();

        var options = new ArchiveExtractionOptions(MaxExtractedBytes: 1_000);

        var ex = Assert.Throws<ArchiveLimitExceededException>(
            () => provider.ExtractToDirectory(archive, destination.Path, options));

        Assert.Equal(ArchiveLimit.ExtractedBytes, ex.Limit);
    }

    [Fact]
    public void Extract_WithinMaxEntries_Succeeds()
    {
        var provider = new TarArchiveProvider();
        using var archive = BuildTar(("a.txt", "a"), ("b.txt", "b"));
        using var destination = new TempDirectory();

        var options = new ArchiveExtractionOptions(MaxEntries: 5);

        provider.ExtractToDirectory(archive, destination.Path, options);

        Assert.True(File.Exists(destination.Combine("a.txt")));
        Assert.True(File.Exists(destination.Combine("b.txt")));
    }

    [Fact]
    public void Extract_ExistingFile_WithoutOverwrite_Throws()
    {
        var provider = new TarArchiveProvider();
        using var destination = new TempDirectory();
        File.WriteAllText(destination.Combine("a.txt"), "original");

        using var archive = BuildTar(("a.txt", "replacement"));

        Assert.Throws<IOException>(
            () => provider.ExtractToDirectory(
                archive,
                destination.Path,
                new ArchiveExtractionOptions(OverwriteFiles: false)));
    }

    [Fact]
    public void Extract_ExistingFile_WithOverwrite_Succeeds()
    {
        var provider = new TarArchiveProvider();
        using var destination = new TempDirectory();
        File.WriteAllText(destination.Combine("a.txt"), "original");

        using var archive = BuildTar(("a.txt", "replacement"));

        provider.ExtractToDirectory(
            archive,
            destination.Path,
            new ArchiveExtractionOptions(OverwriteFiles: true));

        Assert.Equal("replacement", File.ReadAllText(destination.Combine("a.txt")));
    }

    private static MemoryStream BuildTar(params (string Name, string Content)[] entries)
    {
        var provider = new TarArchiveProvider();
        var stream = new MemoryStream();

        using (IArchiveWriter writer = provider.CreateArchive(stream, leaveOpen: true))
        {
            foreach (var (name, content) in entries)
            {
                writer.AddEntry(name, Encoding.UTF8.GetBytes(content));
            }
        }

        stream.Position = 0;
        return stream;
    }
}
