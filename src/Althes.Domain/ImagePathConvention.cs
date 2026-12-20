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
        var ext = extension.TrimStart('.');
        return $"{ImagesRootFolder}/portraits/{characterId}/{portraitId}.{ext}";
    }

    public static string GetSceneImageRelativePath(string storyId, int chapterNumber, string imageId, string extension = "png")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storyId);
        ArgumentException.ThrowIfNullOrWhiteSpace(imageId);
        if (chapterNumber < 1) throw new ArgumentOutOfRangeException(nameof(chapterNumber));
        var ext = extension.TrimStart('.');
        return $"{ImagesRootFolder}/stories/{storyId}/chapters/{chapterNumber:D3}/{imageId}.{ext}";
    }
}
