namespace Althes.Domain;

/// <summary>
/// Relative path conventions for M2 local image storage under &lt;data-root&gt;/images/.
/// Storing relative paths keeps SQLite + images/ portable as a single folder backup.
/// </summary>
public static class ImagePathConvention
{
    public const string ImagesRootFolder = "images";

    public static string GetPortraitRelativePath(string characterId, string portraitId, string extension = "png")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(characterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(portraitId);
        var ext = NormalizeExtension(extension);
        return $"{ImagesRootFolder}/portraits/{characterId}/{portraitId}.{ext}";
    }

    public static string GetLocationImageRelativePath(string locationId, string imageId, string extension = "png")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(locationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(imageId);
        var ext = NormalizeExtension(extension);
        return $"{ImagesRootFolder}/locations/{locationId}/{imageId}.{ext}";
    }

    public static string GetStoryLocationImageRelativePath(string storyId, string storyLocationId, string imageId, string extension = "png")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storyId);
        ArgumentException.ThrowIfNullOrWhiteSpace(storyLocationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(imageId);
        var ext = NormalizeExtension(extension);
        return $"{ImagesRootFolder}/stories/{storyId}/locations/{storyLocationId}-{imageId}.{ext}";
    }

    public static string GetSceneImageRelativePath(string storyId, int chapterNumber, string imageId, string extension = "png")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storyId);
        ArgumentException.ThrowIfNullOrWhiteSpace(imageId);
        if (chapterNumber < 1) throw new ArgumentOutOfRangeException(nameof(chapterNumber));
        var ext = NormalizeExtension(extension);
        return $"{ImagesRootFolder}/stories/{storyId}/chapters/{chapterNumber:D3}/{imageId}.{ext}";
    }

    private static string NormalizeExtension(string extension)
    {
        var ext = extension.Trim().TrimStart('.').ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(ext))
            throw new ArgumentException("Image extension cannot be empty.", nameof(extension));
        return ext;
    }
}
