# Compression & Archive Library
This library outlines how to compress data and create archives (tar) and compressed archives (zip, tar.(compression algo))


## Consuming the library
Compress byte arrays
``` CSharp
ICompressionProvider provider =
    new GZipCompressionProvider();

byte[] compressed = provider.Compress(data);

byte[] decompressed = provider.Decompress(compressed);
```

Compress files

``` CSharp
ICompressionProvider provider =
    new BrotliCompressionProvider();

await using var source = File.OpenRead("data.json");
await using var destination = File.Create("data.json.br");

await provider.CompressAsync(source, destination);
```

Compress data as it is retrieved
```CSharp
ICompressionProvider provider =
    new GZipCompressionProvider();

await using var destination = File.Create("data.gz");

await using var compression =
    provider.CreateCompressionStream(destination);

await using var writer = new StreamWriter(compression);

while (await reader.ReadAsync())
{
    await writer.WriteLineAsync(reader.GetString(0));
}
```

The consuming code does not need to know which compression algorithm is being used.


## Keep serialization independent of compression
I would also avoid incorporating serialization directly into ICompressionProvider.

Instead, you could eventually have a separate serialization abstraction:
public interface ISerializationProvider
{
    Task SerializeAsync<T>(
        Stream destination,
        T value,
        CancellationToken cancellationToken = default);

    Task<T?> DeserializeAsync<T>(
        Stream source,
        CancellationToken cancellationToken = default);
}

This allows you to independently select your serialization and compression strategies.

You can then compose the two abstractions:
await using var compression =
    compressionProvider.CreateCompressionStream(
        destination,
        leaveOpen: true);

await serializationProvider.SerializeAsync(
    compression,
    data);


This gives you a modular data processing pipeline without coupling the underlying implementations.

## Dependency injection
The abstraction also integrates naturally with .NET dependency injection.
services.AddSingleton<ICompressionProvider>(
    new GZipCompressionProvider(
        CompressionLevel.Optimal));


Your consuming service:
public sealed class DataExportService
{
    private readonly ICompressionProvider _compression;

    public DataExportService(
        ICompressionProvider compression)
    {
        _compression = compression;
    }

    public Task ExportAsync(
        Stream source,
        Stream destination)
    {
        return _compression.CompressAsync(
            source,
            destination);
    }
}


Changing the compression algorithm becomes a configuration decision rather than an application code change.

# Z standard examples
```csharp
// Single-threaded compression
var provider = new ZstandardCompressionProvider(
    level: 3,
    workers: 0);

// Multithreaded compression
var provider = new ZstandardCompressionProvider(
    level: 3,
    workers: 4);

// Use available logical processors
var provider = new ZstandardCompressionProvider(
    level: 3,
    workers: Environment.ProcessorCount);
```

# Incremental compression
## Async incremental compression
```csharp
await using var destination = File.Create("data.zst");

await using var compression =
    provider.CreateCompressionStream(destination);

await foreach (byte[] chunk in GetDataAsync())
{
    await compression.WriteAsync(chunk);
}
```

## Asynchronous incremental decompression
```csharp
await using var source = File.OpenRead("data.zst");

await using var decompression =
    provider.CreateDecompressionStream(source);

byte[] buffer = new byte[81920];

int bytesRead;

while ((bytesRead = await decompression.ReadAsync(buffer)) > 0)
{
    // Process decompressed data
    ProcessData(buffer.AsSpan(0, bytesRead));
}
```

# Create a .tar.zst archive
``` CSharp
IArchiveProvider archiveProvider =
    new TarArchiveProvider();

ICompressionProvider compressionProvider =
    new ZstandardCompressionProvider();

await using var destination =
    File.Create("portfolio.tar.zst");

await using var compression =
    compressionProvider.CreateCompressionStream(
        destination,
        leaveOpen: true);

await using var archive =
    await archiveProvider.CreateArchiveAsync(
        compression,
        leaveOpen: true);

foreach (string path in filePaths)
{
    await archive.AddFileAsync(path);
}
```

# Archive and Compression Composition

```Csharp

IArchiveProvider tarGzip =
    new CompressedArchiveProvider(
        new TarArchiveProvider(),
        new GZipCompressionProvider());

IArchiveProvider tarZstandard =
    new CompressedArchiveProvider(
        new TarArchiveProvider(),
        new ZstandardCompressionProvider());

IArchiveProvider tarBrotli =
    new CompressedArchiveProvider(
        new TarArchiveProvider(),
        new BrotliCompressionProvider());

```

From the consuming application's perspective, these behave just like any other archive provider.

``` csharp
await using var destination =
    File.Create("portfolio.tar.zst");

await using var archive =
    await tarZstandard.CreateArchiveAsync(destination);

await archive.AddFileAsync("positions.json");
await archive.AddFileAsync("exposures.csv");
```