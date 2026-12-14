# DeepSigma.Compression

A small, composable .NET library for compression and archive formats. It puts a
single abstraction in front of each concern — compression and archiving — so your
application code never has to know which algorithm or container format is in use.

- **Compression providers:** GZip, Brotli, Zstandard (zstd)
- **Archive providers:** Tar, Zip
- **Composition:** layer any compression over any archive (`tar.gz`, `tar.zst`, `tar.br`)
- **`Archive` facade:** one-line create/extract with format chosen from the file extension
- **Hardened extraction:** path-traversal (zip-slip), absolute-path, and symlink
  rejection, plus decompression-bomb limits
- Synchronous and asynchronous APIs throughout
- Targets **.NET 11** (`net11.0`)

Zstandard support is provided by the .NET base class library — there are no
third-party dependencies.

## Installation

```
dotnet add package DeepSigma.Compression
```

## Core abstractions

| Interface | Purpose |
| --- | --- |
| `ICompressionProvider` | Wraps a stream to compress/decompress with one algorithm |
| `IArchiveProvider` | Creates writers and opens readers for one archive format |
| `IArchiveWriter` | Adds entries to an archive by pushing a source stream |
| `IStreamingArchiveWriter` | Also exposes `CreateEntry` to write an entry's bytes directly |
| `IArchiveReader` | Reads entries sequentially (every format supports this) |
| `IRandomAccessArchiveReader` | Also exposes `Entries` and `OpenEntry(name)` (zip) |

`IArchiveReader`/`IArchiveWriter` are the **unified contract every provider
supports**, so the directory helpers below work for all formats. Random access
and streaming writes are **optional capabilities** that zip additionally
implements.

**Thread safety:** providers (`ICompressionProvider`, `IArchiveProvider`) hold no
mutable state and are safe to reuse and share across threads. A reader or writer,
however, wraps a single stream — use one from a single thread and do not share it.

## Compression

The consuming code does not need to know which algorithm is used — it depends only
on `ICompressionProvider`.

### Byte arrays

```csharp
using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Extensions;
using DeepSigma.Compression.Providers;

ICompressionProvider provider = new GZipCompressionProvider();

byte[] data = File.ReadAllBytes("data.bin");

byte[] compressed = provider.Compress(data);
byte[] original   = provider.Decompress(compressed);
```

### Files and streams

```csharp
ICompressionProvider provider = new BrotliCompressionProvider();

// Compress a file.
await using (var source      = File.OpenRead("data.json"))
await using (var destination = File.Create("data.json.br"))
{
    await provider.CompressAsync(source, destination);
}

// Decompress it back.
await using (var source      = File.OpenRead("data.json.br"))
await using (var destination = File.Create("data.json"))
{
    await provider.DecompressAsync(source, destination);
}
```

### Incremental compression

Wrap a destination stream and write to it as data becomes available:

```csharp
ICompressionProvider provider = new GZipCompressionProvider();

await using var destination = File.Create("data.gz");
await using var compression = provider.CreateCompressionStream(destination);
await using var writer       = new StreamWriter(compression);

// reader here is any data source, e.g. a DbDataReader.
while (await reader.ReadAsync())
{
    await writer.WriteLineAsync(reader.GetString(0));
}
```

### Zstandard options

```csharp
// Quality (level) defaults to 3; a content checksum is appended by default.
var provider = new ZstandardCompressionProvider(quality: 3, appendChecksum: true);
```

### Dependency injection

Because everything is an interface, the algorithm becomes a configuration decision
rather than an application-code change:

```csharp
services.AddSingleton<ICompressionProvider>(
    new GZipCompressionProvider(CompressionLevel.Optimal));

public sealed class DataExportService(ICompressionProvider compression)
{
    public Task ExportAsync(Stream source, Stream destination) =>
        compression.CompressAsync(source, destination);
}
```

## Archives

### The quick way — `Archive`

The `Archive` facade picks the format from the file extension, so you don't need
to know (or name) a provider. One `using`, one call:

```csharp
using DeepSigma.Compression;

// Format is chosen from the extension (.tar, .zip, .tar.gz/.tgz, .tar.br, .tar.zst/.tzst).
Archive.CreateFromDirectory("input-folder", "backup.tar.zst");

Archive.ExtractToDirectory("backup.tar.zst", "restored-folder");
```

You can also detect the format or get a provider from a path:

```csharp
ArchiveFileFormat format = Archive.GetFormat("backup.tgz"); // TarGZip
IArchiveProvider provider = Archive.GetProvider("backup.zip");
```

Use the providers directly (below) when you need custom compression levels or
want to work with streams rather than file paths. Extraction is hardened either
way — see [Extraction safety](#extraction-safety).

File modification times are preserved: `CreateFromDirectory` records each file's
last-write time, and extraction restores it (zip uses two-second resolution).

### Using providers directly

```csharp
using DeepSigma.Compression.Archives.Tar;
using DeepSigma.Compression.Archives.Zip;
using DeepSigma.Compression.Extensions;

IArchiveProvider tar = new TarArchiveProvider();
IArchiveProvider zip = new ZipArchiveProvider();

// Pack a directory into an archive file.
tar.CreateFromDirectory("input-folder", "output.tar");

// Extract it back out.
tar.ExtractToDirectory("output.tar", "restored-folder");
```

### Adding entries directly

```csharp
await using var destination = File.Create("portfolio.zip");
await using var archive     = await zip.CreateArchiveAsync(destination);

await archive.AddFileAsync("positions.json");
await archive.AddFileAsync("exposures.csv", entryName: "data/exposures.csv");
```

### Reading entries

Sequentially (works for any format):

```csharp
await using var source  = File.OpenRead("portfolio.zip");
await using var archive = await zip.OpenArchiveAsync(source);

while (await archive.GetNextEntryAsync() is { } entry)
{
    Console.WriteLine($"{entry.Name} ({entry.Length} bytes)");
}
```

An entry's `DataStream` is owned by the reader and is valid only until the next
`GetNextEntry`/`GetNextEntryAsync` call or until the reader is disposed — copy the
data if you need it to live longer. (Streams from `OpenEntry`, below, are yours to
dispose.)

By name (zip and other random-access formats):

```csharp
using var source  = File.OpenRead("portfolio.zip");
using var archive = zip.OpenArchive(source);

if (archive is IRandomAccessArchiveReader random)
{
    using var stream = random.OpenEntry("data/exposures.csv");
    // ... read stream ...
}
```

## Archive and compression composition

`CompressedArchiveProvider` layers a compression provider over an archive
provider. The result is just another `IArchiveProvider`:

```csharp
IArchiveProvider tarGzip = new CompressedArchiveProvider(
    new TarArchiveProvider(), new GZipCompressionProvider());

IArchiveProvider tarZstd = new CompressedArchiveProvider(
    new TarArchiveProvider(), new ZstandardCompressionProvider());

await using var destination = File.Create("portfolio.tar.zst");
await using var archive     = await tarZstd.CreateArchiveAsync(destination);

await archive.AddFileAsync("positions.json");
await archive.AddFileAsync("exposures.csv");
```

`tarZstd.Format` reports `"tar.zstd"`.

Only streaming archive formats can be composed this way. Zip is already a
compressed, random-access format whose reader needs a seekable stream, so
`CompressedArchiveProvider` rejects a `ZipArchiveProvider` with an
`ArgumentException` — compress a tar archive instead, or use `ZipArchiveProvider`
directly.

## Extraction safety

`ExtractToDirectory` / `ExtractToDirectoryAsync` defend against hostile archives:

- **Path traversal (zip-slip):** entries containing `..`, rooted paths, or drive
  qualifiers are rejected.
- **Symlinks / reparse points:** rejected on both the source and destination paths.
- **Decompression bombs:** cap the work via `ArchiveExtractionOptions`.

```csharp
var options = new ArchiveExtractionOptions(
    OverwriteFiles: false,
    MaxExtractedBytes: 500L * 1024 * 1024, // 500 MB
    MaxEntries: 10_000);

tar.ExtractToDirectory("untrusted.tar", "safe-folder", options);
```

Failures are typed so you can tell a hostile archive from merely corrupt data:

- `ArchiveSecurityException` — an entry with an unsafe name or path (zip-slip,
  absolute/rooted path, reserved filename). Exposes `EntryName`.
- `ArchiveLimitExceededException` — a safety limit was hit. Exposes `Limit`
  (`EntryCount` or `ExtractedBytes`).
- `ArchiveException` — the base type (also used for other malformed-archive errors).
  Catch this to handle any archive failure.

Two extraction guards predate this hierarchy and throw `IOException` instead: a
symlink/reparse point encountered on the extraction path, and a target file that
already exists when `OverwriteFiles` is `false`. Catch `IOException` as well if you
need to handle those.

```csharp
try
{
    Archive.ExtractToDirectory("untrusted.tar", "safe-folder", options);
}
catch (ArchiveSecurityException ex)
{
    logger.LogWarning("Blocked unsafe archive entry: {Entry}", ex.EntryName);
}
catch (ArchiveLimitExceededException ex)
{
    logger.LogWarning("Archive exceeded the {Limit} limit", ex.Limit);
}
```

## Composing with your own serializer

The library deliberately has no serialization abstraction — `ICompressionProvider`
only deals in streams. To serialize-then-compress, write your serializer's output
into the compression stream. Any serializer that writes to a `Stream` works (here,
`System.Text.Json`):

```csharp
ICompressionProvider provider = new GZipCompressionProvider();

await using var destination = File.Create("data.json.gz");
await using var compression = provider.CreateCompressionStream(destination);

await JsonSerializer.SerializeAsync(compression, value);
```

Keeping the two concerns separate lets you choose serialization and compression
independently.

## Requirements

- .NET 11 SDK (`net11.0`)

## License

See [LICENSE](LICENSE).
