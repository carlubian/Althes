namespace Althes.Domain;

public sealed record StoredImageInfo(
    string RelativePath,
    string ContentType,
    string Extension,
    long SizeBytes);

/// <summary>
/// Manages local image files under &lt;data-root&gt;/images/ with format/size validation,
/// path-traversal protection, isolated copies, and entity cleanup.
/// </summary>
public interface ILocalImageStorage
{
    string ImagesRootPath { get; }
    long MaxImageBytes { get; }

    /// <summary>
    /// Validates image bytes (PNG, JPEG, or WebP) and size, then writes atomically to disk.
    /// <paramref name="relativePathFactory"/> receives the detected extension (e.g. "png", "jpg", "webp").
    /// </summary>
    Task<StoredImageInfo> SaveAsync(
        Func<string, string> relativePathFactory,
        Stream content,
        CancellationToken ct = default);

    /// <summary>
    /// Copies an existing stored image to a new relative path (preserving its validated extension).
    /// Returns null if <paramref name="sourceRelativePath"/> is null, whitespace, or not found on disk.
    /// </summary>
    Task<string?> CopyAsync(
        string? sourceRelativePath,
        Func<string, string> targetRelativePathFactory,
        CancellationToken ct = default);

    /// <summary>
    /// Resolves a stored relative path (e.g. "images/portraits/c1/p1.png") to a safe absolute path
    /// inside <see cref="ImagesRootPath"/>. Throws <see cref="InvalidOperationException"/> on path traversal.
    /// </summary>
    string ResolveFullPath(string relativePath);

    /// <summary>
    /// Validates and resolves an existing image file for reading/serving.
    /// </summary>
    bool TryGetFile(string relativePath, out string fullPath, out string contentType);

    bool DeleteFile(string? relativePath);
    void DeleteCharacterDirectory(string characterId);
    void DeleteLocationDirectory(string locationId);
    void DeleteStoryDirectory(string storyId);
    void DeleteStoryChaptersDirectory(string storyId);
}
