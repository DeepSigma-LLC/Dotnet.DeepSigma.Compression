using System.Text;
using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Archives.Zip;
using DeepSigma.Compression.Extensions;
using DeepSigma.Compression.Models;
using Xunit;

namespace DeepSigma.Compression.Test;

/// <summary>
/// Covers the Zip reader/writer interface implementations: sequential
/// <see cref="IArchiveReader"/>, random-access <see cref="IRandomAccessArchiveReader"/>,
/// push-based <see cref="IArchiveWriter"/>, and streaming <see cref="IStreamingArchiveWriter"/>.
/// </summary>
public sealed class ZipArchiveCapabilityTests
{
    [Fact]
    public void ZipReader_SequentialGetNextEntry_YieldsAllEntriesWithData()
    {
        var provider = new ZipArchiveProvider();

        using var stream = BuildZip(
            ("a.txt", "alpha"),
            ("dir/b.txt", "bravo"));

        using var reader = provider.OpenArchive(stream, leaveOpen: true);

        var found = new Dictionary<string, string>();

        while (reader.GetNextEntry() is ArchiveEntry entry)
        {
            if (entry.IsDirectory || entry.DataStream is not Stream data)
                continue;

            using var sr = new StreamReader(data);
            found[entry.Name] = sr.ReadToEnd();
        }

        Assert.Equal("alpha", found["a.txt"]);
        Assert.Equal("bravo", found["dir/b.txt"]);
    }

    [Fact]
    public async Task ZipReader_SequentialGetNextEntryAsync_YieldsAllEntries()
    {
        var provider = new ZipArchiveProvider();

        using var stream = BuildZip(
            ("one.txt", "1"),
            ("two.txt", "2"));

        CancellationToken ct = TestContext.Current.CancellationToken;

        await using var reader = await provider.OpenArchiveAsync(
            stream, leaveOpen: true, cancellationToken: ct);

        var names = new List<string>();

        while (await reader.GetNextEntryAsync(ct) is ArchiveEntry entry)
        {
            names.Add(entry.Name);
        }

        Assert.Equal(["one.txt", "two.txt"], names.Order().ToArray());
    }

    [Fact]
    public void ZipReader_ExposesRandomAccess()
    {
        var provider = new ZipArchiveProvider();

        using var stream = BuildZip(
            ("a.txt", "alpha"),
            ("dir/b.txt", "bravo"));

        using var reader = provider.OpenArchive(stream, leaveOpen: true);

        var random = Assert.IsAssignableFrom<IRandomAccessArchiveReader>(reader);

        Assert.Contains("a.txt", random.Entries);
        Assert.Contains("dir/b.txt", random.Entries);

        using var entry = random.OpenEntry("dir/b.txt");
        using var sr = new StreamReader(entry);
        Assert.Equal("bravo", sr.ReadToEnd());
    }

    [Fact]
    public void ZipReader_OpenEntry_UnknownName_Throws()
    {
        var provider = new ZipArchiveProvider();

        using var stream = BuildZip(("a.txt", "alpha"));
        using var reader = provider.OpenArchive(stream, leaveOpen: true);

        var random = Assert.IsAssignableFrom<IRandomAccessArchiveReader>(reader);

        Assert.Throws<FileNotFoundException>(() => random.OpenEntry("missing.txt"));
    }

    [Fact]
    public void ZipWriter_ExposesStreamingCreateEntry()
    {
        var provider = new ZipArchiveProvider();
        using var stream = new MemoryStream();

        using (var writer = provider.CreateArchive(stream, leaveOpen: true))
        {
            var streaming = Assert.IsAssignableFrom<IStreamingArchiveWriter>(writer);

            using var entry = streaming.CreateEntry("streamed.txt");
            entry.Write(Encoding.UTF8.GetBytes("streamed-content"));
        }

        stream.Position = 0;

        using var reader = provider.OpenArchive(stream, leaveOpen: true);
        var random = Assert.IsAssignableFrom<IRandomAccessArchiveReader>(reader);

        using var read = random.OpenEntry("streamed.txt");
        using var sr = new StreamReader(read);
        Assert.Equal("streamed-content", sr.ReadToEnd());
    }

    [Fact]
    public void ZipReader_PreviousDataStream_IsDisposedOnAdvance()
    {
        var provider = new ZipArchiveProvider();

        using var stream = BuildZip(
            ("a.txt", "alpha"),
            ("b.txt", "bravo"));

        using var reader = provider.OpenArchive(stream, leaveOpen: true);

        ArchiveEntry? first = reader.GetNextEntry();
        Assert.NotNull(first);
        Stream firstData = first!.DataStream!;

        // Advancing must invalidate (dispose) the previous entry's data stream.
        reader.GetNextEntry();

        Assert.Throws<ObjectDisposedException>(() => firstData.ReadByte());
    }

    [Fact]
    public void ZipReader_LastDataStream_IsDisposedWhenReaderDisposed()
    {
        var provider = new ZipArchiveProvider();

        using var stream = BuildZip(("a.txt", "alpha"));

        Stream data;

        using (var reader = provider.OpenArchive(stream, leaveOpen: true))
        {
            ArchiveEntry? entry = reader.GetNextEntry();
            Assert.NotNull(entry);
            data = entry!.DataStream!;
        }

        Assert.Throws<ObjectDisposedException>(() => data.ReadByte());
    }

    [Fact]
    public void ZipReader_RandomAccessStream_IsOwnedByCaller()
    {
        var provider = new ZipArchiveProvider();

        using var stream = BuildZip(("a.txt", "alpha"));
        using var reader = provider.OpenArchive(stream, leaveOpen: true);

        var random = Assert.IsAssignableFrom<IRandomAccessArchiveReader>(reader);

        Stream opened = random.OpenEntry("a.txt");

        // Advancing the sequential cursor must not dispose a caller-owned stream.
        reader.GetNextEntry();

        using var sr = new StreamReader(opened);
        Assert.Equal("alpha", sr.ReadToEnd());
    }

    private static MemoryStream BuildZip(params (string Name, string Content)[] entries)
    {
        var provider = new ZipArchiveProvider();
        var stream = new MemoryStream();

        using (var writer = provider.CreateArchive(stream, leaveOpen: true))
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
