using Althes.Domain;

namespace Althes.Persistence;

public sealed class LocalImageStorage : ILocalImageStorage
{
    public const long DefaultMaxImageBytes = 15L * 1024L * 1024L; // 15 MB

    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase
        : StringComparison.Ordinal;

    private readonly string _imagesRootFullPath;
    private readonly string _imagesRootWithSeparator;

    public string ImagesRootPath => _imagesRootFullPath;
    public long MaxImageBytes { get; }

    public LocalImageStorage(string imagesRootPath, long maxImageBytes = DefaultMaxImageBytes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imagesRootPath);
        if (maxImageBytes <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxImageBytes));

        _imagesRootFullPath = Path.GetFullPath(imagesRootPath)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        _imagesRootWithSeparator = _imagesRootFullPath + Path.DirectorySeparatorChar;
        MaxImageBytes = maxImageBytes;
    }

    public async Task<StoredImageInfo> SaveAsync(
        Func<string, string> relativePathFactory,
        Stream content,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(relativePathFactory);
        ArgumentNullException.ThrowIfNull(content);

        var bytes = await ReadBoundedAsync(content, MaxImageBytes, ct);
        if (bytes.Length == 0)
            throw new InvalidDataException("Image payload is empty.");

        var (ext, contentType) = DetectImageFormat(bytes);
        var relativePath = NormalizeRelativePath(relativePathFactory(ext));
        var fullPath = ResolveFullPath(relativePath);

        var parentDir = Path.GetDirectoryName(fullPath)
            ?? throw new InvalidOperationException($"Cannot determine directory for '{relativePath}'.");
        Directory.CreateDirectory(parentDir);

        var tempPath = $"{fullPath}.{Guid.NewGuid():N}.tmp";
        try
        {
            await File.WriteAllBytesAsync(tempPath, bytes, ct);
            File.Move(tempPath, fullPath, overwrite: true);
        }
        catch
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            throw;
        }

        return new StoredImageInfo(relativePath, contentType, ext, bytes.Length);
    }

    public async Task<string?> CopyAsync(
        string? sourceRelativePath,
        Func<string, string> targetRelativePathFactory,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(targetRelativePathFactory);
        if (string.IsNullOrWhiteSpace(sourceRelativePath))
            return null;

        if (!TryGetFile(sourceRelativePath, out var sourceFullPath, out _))
            return null;

        await using var stream = File.OpenRead(sourceFullPath);
        var saved = await SaveAsync(targetRelativePathFactory, stream, ct);
        return saved.RelativePath;
    }

    public string ResolveFullPath(string relativePath)
    {
        var normalized = NormalizeRelativePath(relativePath);
        var prefix = ImagePathConvention.ImagesRootFolder + "/";
        if (!normalized.StartsWith(prefix, StringComparison.Ordinal))
            throw new InvalidOperationException($"Image path must start with '{prefix}': '{relativePath}'.");

        var inner = normalized[prefix.Length..];
        if (string.IsNullOrWhiteSpace(inner))
            throw new InvalidOperationException($"Image path cannot point to the images root: '{relativePath}'.");

        var segments = inner.Split('/');
        foreach (var seg in segments)
        {
            if (string.IsNullOrWhiteSpace(seg) || seg == "." || seg == ".." || seg.Contains('\\') || seg.Contains(':'))
                throw new InvalidOperationException($"Unsafe segment in image path: '{relativePath}'.");
        }

        var combined = Path.GetFullPath(Path.Combine(_imagesRootFullPath, Path.Combine(segments)));
        if (!combined.StartsWith(_imagesRootWithSeparator, PathComparison))
            throw new InvalidOperationException($"Image path escapes images root: '{relativePath}'.");

        return combined;
    }

    public bool TryGetFile(string relativePath, out string fullPath, out string contentType)
    {
        fullPath = string.Empty;
        contentType = string.Empty;

        if (string.IsNullOrWhiteSpace(relativePath))
            return false;

        try
        {
            var resolved = ResolveFullPath(relativePath);
            if (!File.Exists(resolved))
                return false;

            var ext = Path.GetExtension(resolved).TrimStart('.').ToLowerInvariant();
            contentType = ext switch
            {
                "png" => "image/png",
                "jpg" or "jpeg" => "image/jpeg",
                "webp" => "image/webp",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(contentType))
                return false;

            fullPath = resolved;
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    public bool DeleteFile(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return false;

        string fullPath;
        try
        {
            fullPath = ResolveFullPath(relativePath);
        }
        catch (InvalidOperationException)
        {
            return false;
        }

        if (!File.Exists(fullPath))
            return false;

        File.Delete(fullPath);
        CleanupEmptyParents(Path.GetDirectoryName(fullPath));
        return true;
    }

    public void DeleteCharacterDirectory(string characterId)
        => DeleteSubdirectory("portraits", ValidateSafeId(characterId, nameof(characterId)));

    public void DeleteLocationDirectory(string locationId)
        => DeleteSubdirectory("locations", ValidateSafeId(locationId, nameof(locationId)));

    public void DeleteStoryDirectory(string storyId)
        => DeleteSubdirectory("stories", ValidateSafeId(storyId, nameof(storyId)));

    public void DeleteStoryChaptersDirectory(string storyId)
        => DeleteSubdirectory("stories", ValidateSafeId(storyId, nameof(storyId)), "chapters");

    private void DeleteSubdirectory(params string[] segments)
    {
        var fullDir = Path.GetFullPath(Path.Combine(_imagesRootFullPath, Path.Combine(segments)));
        if (!fullDir.StartsWith(_imagesRootWithSeparator, PathComparison))
            throw new InvalidOperationException("Target directory escapes images root.");

        if (Directory.Exists(fullDir))
        {
            Directory.Delete(fullDir, recursive: true);
            CleanupEmptyParents(Path.GetDirectoryName(fullDir));
        }
    }

    private void CleanupEmptyParents(string? dir)
    {
        while (!string.IsNullOrWhiteSpace(dir))
        {
            var normalizedDir = Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (string.Equals(normalizedDir, _imagesRootFullPath, PathComparison) ||
                !normalizedDir.StartsWith(_imagesRootWithSeparator, PathComparison))
            {
                break;
            }

            if (!Directory.Exists(normalizedDir) || Directory.EnumerateFileSystemEntries(normalizedDir).Any())
                break;

            try
            {
                Directory.Delete(normalizedDir, recursive: false);
            }
            catch
            {
                break;
            }

            dir = Path.GetDirectoryName(normalizedDir);
        }
    }

    private static string ValidateSafeId(string id, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id, paramName);
        var trimmed = id.Trim();
        if (trimmed is "." or ".." || trimmed.Contains('/') || trimmed.Contains('\\') || trimmed.Contains(':'))
            throw new ArgumentException($"Unsafe identifier: '{id}'.", paramName);
        return trimmed;
    }

    private static string NormalizeRelativePath(string relativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        return relativePath.Trim().Replace('\\', '/').TrimStart('/');
    }

    private static async Task<byte[]> ReadBoundedAsync(Stream stream, long maxBytes, CancellationToken ct)
    {
        if (stream.CanSeek && stream.Length > maxBytes)
            throw new InvalidDataException($"Image exceeds maximum allowed size of {maxBytes} bytes.");

        using var ms = new MemoryStream();
        var buffer = new byte[81920];
        long total = 0;
        while (true)
        {
            var read = await stream.ReadAsync(buffer, ct);
            if (read == 0) break;
            total += read;
            if (total > maxBytes)
                throw new InvalidDataException($"Image exceeds maximum allowed size of {maxBytes} bytes.");
            ms.Write(buffer, 0, read);
        }
        return ms.ToArray();
    }

    private static (string Extension, string ContentType) DetectImageFormat(ReadOnlySpan<byte> bytes)
    {
        // PNG: 89 50 4E 47 0D 0A 1A 0A
        if (bytes.Length >= 8 &&
            bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47 &&
            bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A)
        {
            return ("png", "image/png");
        }

        // JPEG: FF D8 FF
        if (bytes.Length >= 3 &&
            bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
        {
            return ("jpg", "image/jpeg");
        }

        // WebP: RIFF....WEBP
        if (bytes.Length >= 12 &&
            bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
            bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50)
        {
            return ("webp", "image/webp");
        }

        throw new InvalidDataException("Unsupported image format. Only PNG, JPEG, and WebP are supported.");
    }
}
