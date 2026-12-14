using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Archives;
using DeepSigma.Compression.Archives.Tar;
using DeepSigma.Compression.Archives.Zip;
using DeepSigma.Compression.Extensions;
using DeepSigma.Compression.Models;
using DeepSigma.Compression.Providers;

namespace DeepSigma.Compression;

/// <summary>
/// Convenience entry point for working with archives by file path. The archive
/// format is detected from the path's extension, so callers do not need to know
/// which provider to construct.
/// </summary>
/// <remarks>
/// Recognized extensions: <c>.tar</c>, <c>.zip</c>, <c>.tar.gz</c>/<c>.tgz</c>,
/// <c>.tar.br</c>, and <c>.tar.zst</c>/<c>.tzst</c>. For custom compression levels
/// or stream-based work, construct the providers directly instead.
/// </remarks>
public static class Archive
{
    /// <summary>
    /// Detects the <see cref="ArchiveFileFormat"/> from a file path's extension.
    /// </summary>
    /// <param name="path">The archive file path.</param>
    /// <returns>The detected format.</returns>
    /// <exception cref="NotSupportedException">The extension is not a recognized archive format.</exception>
    public static ArchiveFileFormat GetFormat(string path)
    {
        if (TryGetFormat(path, out ArchiveFileFormat format))
        {
            return format;
        }

        throw new NotSupportedException(
            $"Could not determine an archive format for '{path}'. Supported " +
            "extensions: .tar, .zip, .tar.gz, .tgz, .tar.br, .tar.zst, .tzst.");
    }

    /// <summary>
    /// Attempts to detect the <see cref="ArchiveFileFormat"/> from a file path's extension.
    /// </summary>
    /// <param name="path">The archive file path.</param>
    /// <param name="format">The detected format when the method returns <c>true</c>.</param>
    /// <returns><c>true</c> if the extension was recognized; otherwise <c>false</c>.</returns>
    public static bool TryGetFormat(string path, out ArchiveFileFormat format)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        string p = path.Trim();

        // Multi-part extensions are checked before their single-part suffixes.
        if (HasSuffix(p, ".tar.gz") || HasSuffix(p, ".tgz"))
        {
            format = ArchiveFileFormat.TarGZip;
            return true;
        }

        if (HasSuffix(p, ".tar.zst") || HasSuffix(p, ".tzst"))
        {
            format = ArchiveFileFormat.TarZstandard;
            return true;
        }

        if (HasSuffix(p, ".tar.br"))
        {
            format = ArchiveFileFormat.TarBrotli;
            return true;
        }

        if (HasSuffix(p, ".zip"))
        {
            format = ArchiveFileFormat.Zip;
            return true;
        }

        if (HasSuffix(p, ".tar"))
        {
            format = ArchiveFileFormat.Tar;
            return true;
        }

        format = default;
        return false;
    }

    /// <summary>
    /// Creates a provider for the given format, using default compression settings.
    /// </summary>
    /// <param name="format">The archive format.</param>
    /// <returns>An <see cref="IArchiveProvider"/> for the format.</returns>
    public static IArchiveProvider GetProvider(ArchiveFileFormat format)
    {
        return format switch
        {
            ArchiveFileFormat.Tar => new TarArchiveProvider(),
            ArchiveFileFormat.Zip => new ZipArchiveProvider(),
            ArchiveFileFormat.TarGZip => new CompressedArchiveProvider(
                new TarArchiveProvider(), new GZipCompressionProvider()),
            ArchiveFileFormat.TarBrotli => new CompressedArchiveProvider(
                new TarArchiveProvider(), new BrotliCompressionProvider()),
            ArchiveFileFormat.TarZstandard => new CompressedArchiveProvider(
                new TarArchiveProvider(), new ZstandardCompressionProvider()),
            _ => throw new NotSupportedException($"Unsupported archive format: {format}.")
        };
    }

    /// <summary>
    /// Creates a provider for the archive at the given path, detecting the format from its extension.
    /// </summary>
    /// <param name="path">The archive file path.</param>
    /// <returns>An <see cref="IArchiveProvider"/> for the detected format.</returns>
    /// <exception cref="NotSupportedException">The extension is not a recognized archive format.</exception>
    public static IArchiveProvider GetProvider(string path)
    {
        return GetProvider(GetFormat(path));
    }

    /// <summary>
    /// Packs a directory into a new archive file, choosing the format from the destination extension.
    /// </summary>
    /// <param name="sourceDirectory">The directory whose contents are archived.</param>
    /// <param name="destinationArchivePath">The archive file to create. Must be outside <paramref name="sourceDirectory"/> and must not already exist.</param>
    /// <param name="options">Options controlling how the directory is packed.</param>
    /// <exception cref="NotSupportedException">The destination extension is not a recognized archive format.</exception>
    public static void CreateFromDirectory(
        string sourceDirectory,
        string destinationArchivePath,
        ArchiveCreationOptions? options = null)
    {
        GetProvider(destinationArchivePath)
            .CreateFromDirectory(sourceDirectory, destinationArchivePath, options);
    }

    /// <summary>
    /// Asynchronously packs a directory into a new archive file, choosing the format from the destination extension.
    /// </summary>
    /// <param name="sourceDirectory">The directory whose contents are archived.</param>
    /// <param name="destinationArchivePath">The archive file to create. Must be outside <paramref name="sourceDirectory"/> and must not already exist.</param>
    /// <param name="options">Options controlling how the directory is packed.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <exception cref="NotSupportedException">The destination extension is not a recognized archive format.</exception>
    public static Task CreateFromDirectoryAsync(
        string sourceDirectory,
        string destinationArchivePath,
        ArchiveCreationOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        return GetProvider(destinationArchivePath)
            .CreateFromDirectoryAsync(sourceDirectory, destinationArchivePath, options, cancellationToken);
    }

    /// <summary>
    /// Extracts an archive file to a directory, choosing the format from the source extension.
    /// </summary>
    /// <param name="sourceArchivePath">The archive file to extract.</param>
    /// <param name="destinationDirectory">The directory to extract into. Created if it does not exist.</param>
    /// <param name="options">Extraction options, including safety limits.</param>
    /// <exception cref="NotSupportedException">The source extension is not a recognized archive format.</exception>
    /// <exception cref="ArchiveSecurityException">An entry has an unsafe name or path (for example zip-slip).</exception>
    /// <exception cref="ArchiveLimitExceededException">A safety limit in <paramref name="options"/> was exceeded.</exception>
    public static void ExtractToDirectory(
        string sourceArchivePath,
        string destinationDirectory,
        ArchiveExtractionOptions? options = null)
    {
        GetProvider(sourceArchivePath)
            .ExtractToDirectory(sourceArchivePath, destinationDirectory, options);
    }

    /// <summary>
    /// Asynchronously extracts an archive file to a directory, choosing the format from the source extension.
    /// </summary>
    /// <param name="sourceArchivePath">The archive file to extract.</param>
    /// <param name="destinationDirectory">The directory to extract into. Created if it does not exist.</param>
    /// <param name="options">Extraction options, including safety limits.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <exception cref="NotSupportedException">The source extension is not a recognized archive format.</exception>
    /// <exception cref="ArchiveSecurityException">An entry has an unsafe name or path (for example zip-slip).</exception>
    /// <exception cref="ArchiveLimitExceededException">A safety limit in <paramref name="options"/> was exceeded.</exception>
    public static Task ExtractToDirectoryAsync(
        string sourceArchivePath,
        string destinationDirectory,
        ArchiveExtractionOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        return GetProvider(sourceArchivePath)
            .ExtractToDirectoryAsync(sourceArchivePath, destinationDirectory, options, cancellationToken);
    }

    private static bool HasSuffix(string path, string suffix)
    {
        return path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase);
    }
}
