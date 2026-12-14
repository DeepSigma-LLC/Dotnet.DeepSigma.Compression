using DeepSigma.Compression.Abstraction;
using DeepSigma.Compression.Models;

namespace DeepSigma.Compression.Extensions;

/// <summary>
/// High-level helpers for packing a directory into an archive and extracting an
/// archive back to a directory. Extraction is hardened against path traversal
/// (zip-slip), absolute paths, reparse points/symlinks, and decompression bombs
/// via the limits on <see cref="ArchiveExtractionOptions"/>.
/// </summary>
public static class ArchiveFileSystemExtensions
{
    private const int BufferSize = 81920;

    #region Directory Creation - Stream

    /// <summary>
    /// Packs the contents of <paramref name="sourceDirectory"/> into an archive written to <paramref name="destination"/>.
    /// </summary>
    /// <param name="provider">The archive provider.</param>
    /// <param name="sourceDirectory">The directory whose contents are archived.</param>
    /// <param name="destination">The stream that receives the archive bytes.</param>
    /// <param name="options">Options controlling how the directory is packed. Defaults to <see cref="ArchiveCreationOptions"/> defaults.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="destination"/> open after writing.</param>
    public static void CreateFromDirectory(
        this IArchiveProvider provider,
        string sourceDirectory,
        Stream destination,
        ArchiveCreationOptions? options = null,
        bool leaveOpen = false)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(destination);

        options ??= new ArchiveCreationOptions();

        string root = GetSourceDirectory(sourceDirectory);
        string prefix = GetEntryPrefix(root, options);

        using var archive = provider.CreateArchive(
            destination,
            leaveOpen);

        if (options.IncludeBaseDirectory)
        {
            archive.AddDirectory(prefix, Directory.GetLastWriteTime(root));
        }

        foreach (string path in EnumerateEntries(root))
        {
            string name = prefix + GetEntryName(root, path);

            if (Directory.Exists(path))
            {
                if (options.IncludeEmptyDirectories)
                {
                    archive.AddDirectory(name, Directory.GetLastWriteTime(path));
                }

                continue;
            }

            using var source = File.OpenRead(path);

            archive.AddEntry(name, source, File.GetLastWriteTime(path));
        }
    }

    /// <summary>
    /// Asynchronously packs the contents of <paramref name="sourceDirectory"/> into an archive written to <paramref name="destination"/>.
    /// </summary>
    /// <param name="provider">The archive provider.</param>
    /// <param name="sourceDirectory">The directory whose contents are archived.</param>
    /// <param name="destination">The stream that receives the archive bytes.</param>
    /// <param name="options">Options controlling how the directory is packed. Defaults to <see cref="ArchiveCreationOptions"/> defaults.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="destination"/> open after writing.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    public static async Task CreateFromDirectoryAsync(
        this IArchiveProvider provider,
        string sourceDirectory,
        Stream destination,
        ArchiveCreationOptions? options = null,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(destination);

        cancellationToken.ThrowIfCancellationRequested();

        options ??= new ArchiveCreationOptions();

        string root = GetSourceDirectory(sourceDirectory);
        string prefix = GetEntryPrefix(root, options);

        await using var archive =
            await provider.CreateArchiveAsync(
                destination,
                leaveOpen,
                cancellationToken);

        if (options.IncludeBaseDirectory)
        {
            await archive.AddDirectoryAsync(
                prefix,
                Directory.GetLastWriteTime(root),
                cancellationToken);
        }

        foreach (string path in EnumerateEntries(root))
        {
            cancellationToken.ThrowIfCancellationRequested();

            string name = prefix + GetEntryName(root, path);

            if (Directory.Exists(path))
            {
                if (options.IncludeEmptyDirectories)
                {
                    await archive.AddDirectoryAsync(
                        name,
                        Directory.GetLastWriteTime(path),
                        cancellationToken);
                }

                continue;
            }

            await using var source = OpenReadAsync(path);

            await archive.AddEntryAsync(
                name,
                source,
                File.GetLastWriteTime(path),
                cancellationToken);
        }
    }

    #endregion

    #region Directory Creation - File Path

    /// <summary>
    /// Packs the contents of <paramref name="sourceDirectory"/> into a new archive file at <paramref name="destinationArchivePath"/>.
    /// </summary>
    /// <param name="provider">The archive provider.</param>
    /// <param name="sourceDirectory">The directory whose contents are archived.</param>
    /// <param name="destinationArchivePath">The path of the archive file to create. Must be outside <paramref name="sourceDirectory"/> and must not already exist.</param>
    /// <param name="options">Options controlling how the directory is packed. Defaults to <see cref="ArchiveCreationOptions"/> defaults.</param>
    public static void CreateFromDirectory(
        this IArchiveProvider provider,
        string sourceDirectory,
        string destinationArchivePath,
        ArchiveCreationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(provider);

        string root = GetSourceDirectory(sourceDirectory);

        ValidateArchiveDestination(
            root,
            destinationArchivePath);

        using var destination = new FileStream(
            destinationArchivePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            BufferSize);

        provider.CreateFromDirectory(
            root,
            destination,
            options,
            leaveOpen: true);
    }

    /// <summary>
    /// Asynchronously packs the contents of <paramref name="sourceDirectory"/> into a new archive file at <paramref name="destinationArchivePath"/>.
    /// </summary>
    /// <param name="provider">The archive provider.</param>
    /// <param name="sourceDirectory">The directory whose contents are archived.</param>
    /// <param name="destinationArchivePath">The path of the archive file to create. Must be outside <paramref name="sourceDirectory"/> and must not already exist.</param>
    /// <param name="options">Options controlling how the directory is packed. Defaults to <see cref="ArchiveCreationOptions"/> defaults.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    public static async Task CreateFromDirectoryAsync(
        this IArchiveProvider provider,
        string sourceDirectory,
        string destinationArchivePath,
        ArchiveCreationOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(provider);

        cancellationToken.ThrowIfCancellationRequested();

        string root = GetSourceDirectory(sourceDirectory);

        ValidateArchiveDestination(
            root,
            destinationArchivePath);

        await using var destination = OpenWriteAsync(
            destinationArchivePath,
            overwrite: false);

        await provider.CreateFromDirectoryAsync(
            root,
            destination,
            options,
            leaveOpen: true,
            cancellationToken: cancellationToken);
    }

    #endregion

    #region Directory Extraction - Stream

    /// <summary>
    /// Extracts the archive in <paramref name="source"/> to <paramref name="destinationDirectory"/>.
    /// </summary>
    /// <param name="provider">The archive provider.</param>
    /// <param name="source">The stream containing the archive bytes.</param>
    /// <param name="destinationDirectory">The directory to extract into. Created if it does not exist.</param>
    /// <param name="options">Extraction options, including safety limits. Defaults to <see cref="ArchiveExtractionOptions"/> defaults.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="source"/> open after extraction.</param>
    /// <exception cref="ArchiveSecurityException">An entry has an unsafe name or path (for example zip-slip).</exception>
    /// <exception cref="ArchiveLimitExceededException">A safety limit in <paramref name="options"/> was exceeded.</exception>
    public static void ExtractToDirectory(
        this IArchiveProvider provider,
        Stream source,
        string destinationDirectory,
        ArchiveExtractionOptions? options = null,
        bool leaveOpen = false)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(source);

        options ??= new ArchiveExtractionOptions();

        ValidateExtractionOptions(options);

        string root = PrepareExtractionDirectory(
            destinationDirectory);

        using var archive = provider.OpenArchive(
            source,
            leaveOpen);

        long entryCount = 0;
        long totalBytes = 0;

        byte[] buffer = new byte[BufferSize];

        while (archive.GetNextEntry() is ArchiveEntry entry)
        {
            ValidateEntryCount(++entryCount, options);

            string path = GetExtractionPath(
                root,
                entry.Name);

            EnsureNoReparsePoints(path);

            if (entry.IsDirectory)
            {
                Directory.CreateDirectory(path);
                continue;
            }

            if (entry.DataStream is not Stream data)
            {
                throw new ArchiveException(
                    $"Unsupported archive entry: {entry.Name}");
            }

            Directory.CreateDirectory(
                Path.GetDirectoryName(path)!);

            EnsureNoReparsePoints(path);

            using (var destination = new FileStream(
                path,
                options.OverwriteFiles
                    ? FileMode.Create
                    : FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                BufferSize))
            {
                int bytesRead;

                while ((bytesRead = data.Read(
                    buffer, 0, buffer.Length)) > 0)
                {
                    ValidateExtractedSize(
                        totalBytes,
                        bytesRead,
                        options);

                    destination.Write(
                        buffer,
                        0,
                        bytesRead);

                    totalBytes += bytesRead;
                }
            }

            RestoreLastModified(path, entry.LastModified);
        }
    }

    /// <summary>
    /// Asynchronously extracts the archive in <paramref name="source"/> to <paramref name="destinationDirectory"/>.
    /// </summary>
    /// <param name="provider">The archive provider.</param>
    /// <param name="source">The stream containing the archive bytes.</param>
    /// <param name="destinationDirectory">The directory to extract into. Created if it does not exist.</param>
    /// <param name="options">Extraction options, including safety limits. Defaults to <see cref="ArchiveExtractionOptions"/> defaults.</param>
    /// <param name="leaveOpen"><c>true</c> to leave <paramref name="source"/> open after extraction.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <exception cref="ArchiveSecurityException">An entry has an unsafe name or path (for example zip-slip).</exception>
    /// <exception cref="ArchiveLimitExceededException">A safety limit in <paramref name="options"/> was exceeded.</exception>
    public static async Task ExtractToDirectoryAsync(
        this IArchiveProvider provider,
        Stream source,
        string destinationDirectory,
        ArchiveExtractionOptions? options = null,
        bool leaveOpen = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(source);

        cancellationToken.ThrowIfCancellationRequested();

        options ??= new ArchiveExtractionOptions();

        ValidateExtractionOptions(options);

        string root = PrepareExtractionDirectory(
            destinationDirectory);

        await using var archive =
            await provider.OpenArchiveAsync(
                source,
                leaveOpen,
                cancellationToken);

        long entryCount = 0;
        long totalBytes = 0;

        byte[] buffer = new byte[BufferSize];

        while (await archive.GetNextEntryAsync(
                   cancellationToken) is ArchiveEntry entry)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ValidateEntryCount(++entryCount, options);

            string path = GetExtractionPath(
                root,
                entry.Name);

            EnsureNoReparsePoints(path);

            if (entry.IsDirectory)
            {
                Directory.CreateDirectory(path);
                continue;
            }

            if (entry.DataStream is not Stream data)
            {
                throw new ArchiveException(
                    $"Unsupported archive entry: {entry.Name}");
            }

            Directory.CreateDirectory(
                Path.GetDirectoryName(path)!);

            EnsureNoReparsePoints(path);

            await using (var destination = OpenWriteAsync(
                path,
                options.OverwriteFiles))
            {
                int bytesRead;

                while ((bytesRead = await data.ReadAsync(
                    buffer.AsMemory(),
                    cancellationToken)) > 0)
                {
                    ValidateExtractedSize(
                        totalBytes,
                        bytesRead,
                        options);

                    await destination.WriteAsync(
                        buffer.AsMemory(0, bytesRead),
                        cancellationToken);

                    totalBytes += bytesRead;
                }
            }

            RestoreLastModified(path, entry.LastModified);
        }
    }

    #endregion

    #region Directory Extraction - File Path

    /// <summary>
    /// Extracts the archive file at <paramref name="sourceArchivePath"/> to <paramref name="destinationDirectory"/>.
    /// </summary>
    /// <param name="provider">The archive provider.</param>
    /// <param name="sourceArchivePath">The path of the archive file to extract.</param>
    /// <param name="destinationDirectory">The directory to extract into. Created if it does not exist.</param>
    /// <param name="options">Extraction options, including safety limits. Defaults to <see cref="ArchiveExtractionOptions"/> defaults.</param>
    /// <exception cref="ArchiveSecurityException">An entry has an unsafe name or path (for example zip-slip).</exception>
    /// <exception cref="ArchiveLimitExceededException">A safety limit in <paramref name="options"/> was exceeded.</exception>
    public static void ExtractToDirectory(
        this IArchiveProvider provider,
        string sourceArchivePath,
        string destinationDirectory,
        ArchiveExtractionOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(provider);

        using var source = File.OpenRead(
            sourceArchivePath);

        provider.ExtractToDirectory(
            source,
            destinationDirectory,
            options,
            leaveOpen: true);
    }

    /// <summary>
    /// Asynchronously extracts the archive file at <paramref name="sourceArchivePath"/> to <paramref name="destinationDirectory"/>.
    /// </summary>
    /// <param name="provider">The archive provider.</param>
    /// <param name="sourceArchivePath">The path of the archive file to extract.</param>
    /// <param name="destinationDirectory">The directory to extract into. Created if it does not exist.</param>
    /// <param name="options">Extraction options, including safety limits. Defaults to <see cref="ArchiveExtractionOptions"/> defaults.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <exception cref="ArchiveSecurityException">An entry has an unsafe name or path (for example zip-slip).</exception>
    /// <exception cref="ArchiveLimitExceededException">A safety limit in <paramref name="options"/> was exceeded.</exception>
    public static async Task ExtractToDirectoryAsync(
        this IArchiveProvider provider,
        string sourceArchivePath,
        string destinationDirectory,
        ArchiveExtractionOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(provider);

        cancellationToken.ThrowIfCancellationRequested();

        await using var source = OpenReadAsync(
            sourceArchivePath);

        await provider.ExtractToDirectoryAsync(
            source,
            destinationDirectory,
            options,
            leaveOpen: true,
            cancellationToken: cancellationToken);
    }

    #endregion

    #region Directory Helpers

    private static string GetSourceDirectory(
        string sourceDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            sourceDirectory);

        string root = Path.GetFullPath(sourceDirectory);

        if (!Directory.Exists(root))
        {
            throw new DirectoryNotFoundException(root);
        }

        EnsureNoReparsePoints(root);

        return root;
    }

    private static string PrepareExtractionDirectory(
        string destinationDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            destinationDirectory);

        string root = Path.GetFullPath(
            destinationDirectory);

        EnsureNoReparsePoints(root);

        Directory.CreateDirectory(root);

        EnsureNoReparsePoints(root);

        return root;
    }

    private static IEnumerable<string> EnumerateEntries(
        string root)
    {
        return Directory.EnumerateFileSystemEntries(
            root,
            "*",
            new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = false,
                AttributesToSkip = FileAttributes.ReparsePoint,
                ReturnSpecialDirectories = false
            });
    }

    private static string GetEntryPrefix(
        string root,
        ArchiveCreationOptions options)
    {
        if (!options.IncludeBaseDirectory)
        {
            return string.Empty;
        }

        string name = new DirectoryInfo(root).Name;

        if (string.IsNullOrWhiteSpace(name) ||
            name.Contains(':') ||
            name.Contains('/') ||
            name.Contains('\\'))
        {
            throw new ArgumentException(
                "Cannot include a filesystem root " +
                "as an archive base directory.");
        }

        return name + "/";
    }

    private static string GetEntryName(
        string root,
        string path)
    {
        return Path.GetRelativePath(root, path)
            .Replace(Path.DirectorySeparatorChar, '/');
    }

    #endregion

    #region Stream Helpers

    private static FileStream OpenReadAsync(string path)
    {
        return new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            BufferSize,
            FileOptions.Asynchronous |
            FileOptions.SequentialScan);
    }

    private static FileStream OpenWriteAsync(
        string path,
        bool overwrite)
    {
        return new FileStream(
            path,
            overwrite
                ? FileMode.Create
                : FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            BufferSize,
            FileOptions.Asynchronous |
            FileOptions.SequentialScan);
    }

    #endregion

    #region Validation and Security

    private static void ValidateArchiveDestination(
        string sourceDirectory,
        string destinationArchivePath)
    {
        string root = Path.GetFullPath(sourceDirectory);

        string destination = Path.GetFullPath(
            destinationArchivePath);

        if (IsWithinDirectory(root, destination))
        {
            throw new ArgumentException(
                "The archive destination must be outside " +
                "the source directory.",
                nameof(destinationArchivePath));
        }

        EnsureNoReparsePoints(destination);
    }

    private static string GetExtractionPath(
        string root,
        string entryName)
    {
        if (string.IsNullOrWhiteSpace(entryName))
        {
            throw new ArchiveException(
                "Archive entry name cannot be empty.");
        }

        // Normalize archive path separators.
        string normalized = entryName.Replace('\\', '/');

        if (normalized.StartsWith('/') ||
            normalized.Contains(':') ||
            Path.IsPathRooted(normalized))
        {
            throw new ArchiveSecurityException(
                $"Invalid archive entry path: {entryName}", entryName);
        }

        string[] segments = normalized.Split(
            '/',
            StringSplitOptions.RemoveEmptyEntries);

        if (segments.Length == 0)
        {
            throw new ArchiveSecurityException(
                $"Invalid archive entry path: {entryName}", entryName);
        }

        foreach (string segment in segments)
        {
            if (segment == "." ||
                segment == ".." ||
                segment.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArchiveSecurityException(
                    $"Invalid archive entry path: {entryName}", entryName);
            }

            if (OperatingSystem.IsWindows() &&
                (segment.EndsWith('.') ||
                 segment.EndsWith(' ') ||
                 IsWindowsReservedName(segment)))
            {
                throw new ArchiveSecurityException(
                    $"Invalid Windows filename: {segment}", entryName);
            }
        }

        string destination = Path.GetFullPath(
            Path.Combine(root, normalized));

        if (!IsWithinDirectory(root, destination) ||
            Path.GetRelativePath(root, destination) == ".")
        {
            throw new ArchiveSecurityException(
                $"Archive entry escapes the destination: {entryName}", entryName);
        }

        return destination;
    }

    private static bool IsWithinDirectory(
        string root,
        string path)
    {
        string relative = Path.GetRelativePath(root, path);

        return !Path.IsPathRooted(relative) &&
               relative != ".." &&
               !relative.StartsWith(
                   ".." + Path.DirectorySeparatorChar,
                   StringComparison.Ordinal);
    }

    private static void EnsureNoReparsePoints(string path)
    {
        string? current = Path.GetFullPath(path);

        while (current is not null)
        {
            try
            {
                FileAttributes attributes =
                    File.GetAttributes(current);

                if ((attributes & FileAttributes.ReparsePoint) != 0)
                {
                    throw new IOException(
                        $"Symbolic links and reparse points " +
                        $"are not supported: {current}");
                }
            }
            catch (FileNotFoundException)
            {
                // Path does not exist yet.
            }
            catch (DirectoryNotFoundException)
            {
                // Parent directory does not exist yet.
            }

            current = Path.GetDirectoryName(current);
        }
    }

    private static bool IsWindowsReservedName(string name)
    {
        string stem = name.Split('.')[0]
            .TrimEnd(' ')
            .ToUpperInvariant();

        if (stem is "CON" or "PRN" or "AUX" or "NUL"
            or "CONIN$" or "CONOUT$")
        {
            return true;
        }

        return stem.Length == 4 &&
               (stem.StartsWith("COM", StringComparison.Ordinal) ||
                stem.StartsWith("LPT", StringComparison.Ordinal)) &&
               "123456789\u00B9\u00B2\u00B3".Contains(stem[3]);
    }

    private static void ValidateExtractionOptions(
        ArchiveExtractionOptions options)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(
            options.MaxEntries);

        ArgumentOutOfRangeException.ThrowIfNegative(
            options.MaxExtractedBytes);
    }

    private static void ValidateEntryCount(
        long entryCount,
        ArchiveExtractionOptions options)
    {
        if (entryCount > options.MaxEntries)
        {
            throw new ArchiveLimitExceededException(
                ArchiveLimit.EntryCount,
                "Maximum archive entry count exceeded.");
        }
    }

    private static void RestoreLastModified(
        string path,
        DateTimeOffset lastModified)
    {
        // Only files have their timestamp restored; directory times are left as
        // written since creating children would change them anyway. Skip unset
        // sentinels and never let a timestamp failure abort extraction.
        if (lastModified == default)
        {
            return;
        }

        try
        {
            File.SetLastWriteTimeUtc(path, lastModified.UtcDateTime);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
        catch (ArgumentOutOfRangeException)
        {
        }
    }

    private static void ValidateExtractedSize(
        long totalBytes,
        int bytesRead,
        ArchiveExtractionOptions options)
    {
        if (bytesRead > options.MaxExtractedBytes - totalBytes)
        {
            throw new ArchiveLimitExceededException(
                ArchiveLimit.ExtractedBytes,
                "Maximum extracted archive size exceeded.");
        }
    }

    #endregion
}