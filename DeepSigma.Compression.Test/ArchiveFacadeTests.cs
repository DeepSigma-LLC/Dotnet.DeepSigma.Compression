using DeepSigma.Compression;
using DeepSigma.Compression.Test.TestHelpers;
using Xunit;

namespace DeepSigma.Compression.Test;

public sealed class ArchiveFacadeTests
{
    [Theory]
    [InlineData("backup.tar", ArchiveFileFormat.Tar)]
    [InlineData("backup.zip", ArchiveFileFormat.Zip)]
    [InlineData("BACKUP.ZIP", ArchiveFileFormat.Zip)]
    [InlineData("backup.tar.gz", ArchiveFileFormat.TarGZip)]
    [InlineData("backup.tgz", ArchiveFileFormat.TarGZip)]
    [InlineData("backup.tar.br", ArchiveFileFormat.TarBrotli)]
    [InlineData("backup.tar.zst", ArchiveFileFormat.TarZstandard)]
    [InlineData("backup.tzst", ArchiveFileFormat.TarZstandard)]
    [InlineData("/some/dir/backup.TAR.GZ", ArchiveFileFormat.TarGZip)]
    public void GetFormat_DetectsFromExtension(string path, ArchiveFileFormat expected)
    {
        Assert.Equal(expected, Archive.GetFormat(path));
    }

    [Theory]
    [InlineData("data.gz")]   // single-stream compression, not an archive
    [InlineData("data.br")]
    [InlineData("data.zst")]
    [InlineData("notes.txt")]
    [InlineData("archive")]
    public void GetFormat_UnknownExtension_Throws(string path)
    {
        Assert.False(Archive.TryGetFormat(path, out _));
        Assert.Throws<NotSupportedException>(() => Archive.GetFormat(path));
    }

    [Theory]
    [InlineData("out.tar")]
    [InlineData("out.zip")]
    [InlineData("out.tar.gz")]
    [InlineData("out.tar.zst")]
    public void Facade_CreateFromDirectory_Then_ExtractToDirectory_RoundTrips(string archiveName)
    {
        using var source = new TempDirectory();
        File.WriteAllText(source.Combine("a.txt"), "alpha");
        Directory.CreateDirectory(source.Combine("nested"));
        File.WriteAllText(source.Combine("nested", "b.txt"), "bravo");

        using var workspace = new TempDirectory();
        string archivePath = workspace.Combine(archiveName);

        Archive.CreateFromDirectory(source.Path, archivePath);
        Assert.True(File.Exists(archivePath));

        using var destination = new TempDirectory();
        Archive.ExtractToDirectory(archivePath, destination.Path);

        Assert.Equal("alpha", File.ReadAllText(destination.Combine("a.txt")));
        Assert.Equal("bravo", File.ReadAllText(destination.Combine("nested", "b.txt")));
    }

    [Fact]
    public async Task Facade_Async_RoundTrips()
    {
        CancellationToken ct = TestContext.Current.CancellationToken;

        using var source = new TempDirectory();
        await File.WriteAllTextAsync(source.Combine("a.txt"), "alpha", ct);

        using var workspace = new TempDirectory();
        string archivePath = workspace.Combine("out.tar.zst");

        await Archive.CreateFromDirectoryAsync(source.Path, archivePath, cancellationToken: ct);

        using var destination = new TempDirectory();
        await Archive.ExtractToDirectoryAsync(archivePath, destination.Path, cancellationToken: ct);

        Assert.Equal("alpha", await File.ReadAllTextAsync(destination.Combine("a.txt"), ct));
    }

    [Fact]
    public void GetProvider_ReturnsFormatMatchingProvider()
    {
        Assert.Equal("zip", Archive.GetProvider("x.zip").Format);
        Assert.Equal("tar", Archive.GetProvider("x.tar").Format);
        Assert.Equal("tar.zstd", Archive.GetProvider("x.tar.zst").Format);
    }
}
