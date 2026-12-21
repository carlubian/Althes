using Althes.Domain;
using Althes.Persistence;

namespace Althes.Memory.Tests;

public sealed class ImageStorageAndMigrationTests : IDisposable
{
    private static readonly byte[] MinimalPng = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];
    private static readonly byte[] MinimalJpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46];
    private static readonly byte[] MinimalWebp = [0x52, 0x49, 0x46, 0x46, 0x10, 0x00, 0x00, 0x00, 0x57, 0x45, 0x42, 0x50, 0x56, 0x50, 0x38, 0x20];

    private readonly string _tempRoot;
    private readonly string _dbPath;
    private readonly string _imagesRoot;
    private readonly string _connStr;

    public ImageStorageAndMigrationTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"althes-m2p1-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempRoot);
        _dbPath = Path.Combine(_tempRoot, "althes.db");
        _imagesRoot = Path.Combine(_tempRoot, "images");
        _connStr = SqliteDatabaseInitializer.BuildConnectionString(_dbPath);
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        try { if (Directory.Exists(_tempRoot)) Directory.Delete(_tempRoot, recursive: true); } catch { }
    }

    private async Task<SqliteStoryRepository> CreateInitializedRepoAsync()
    {
        var init = new SqliteDatabaseInitializer(_connStr);
        await init.InitializeAsync();
        return new SqliteStoryRepository(_connStr);
    }

    [Fact]
    public async Task LocalImageStorage_ValidatesFormatsAndSizes_AndGuardsPaths()
    {
        var storage = new LocalImageStorage(_imagesRoot, maxImageBytes: 64);

        // PNG, JPEG, WebP all succeed with magic-byte detected extension & MIME type
        await using (var pngStream = new MemoryStream(MinimalPng))
        {
            var info = await storage.SaveAsync(ext => ImagePathConvention.GetPortraitRelativePath("char-1", "p1", ext), pngStream);
            Assert.Equal("images/portraits/char-1/p1.png", info.RelativePath);
            Assert.Equal("image/png", info.ContentType);
            Assert.Equal("png", info.Extension);
            Assert.Equal(MinimalPng.Length, info.SizeBytes);
            Assert.True(storage.TryGetFile(info.RelativePath, out var fullPath, out var mime));
            Assert.Equal("image/png", mime);
            Assert.True(File.Exists(fullPath));
            Assert.StartsWith(_imagesRoot, fullPath, StringComparison.OrdinalIgnoreCase);
        }

        await using (var jpgStream = new MemoryStream(MinimalJpeg))
        {
            var info = await storage.SaveAsync(ext => ImagePathConvention.GetLocationImageRelativePath("loc-1", "ref1", ext), jpgStream);
            Assert.Equal("images/locations/loc-1/ref1.jpg", info.RelativePath);
            Assert.Equal("image/jpeg", info.ContentType);
        }

        await using (var webpStream = new MemoryStream(MinimalWebp))
        {
            var info = await storage.SaveAsync(ext => ImagePathConvention.GetSceneImageRelativePath("story-1", 2, "img1", ext), webpStream);
            Assert.Equal("images/stories/story-1/chapters/002/img1.webp", info.RelativePath);
            Assert.Equal("image/webp", info.ContentType);
        }

        // Unsupported format rejected
        await using (var badStream = new MemoryStream("not-an-image"u8.ToArray()))
        {
            await Assert.ThrowsAsync<InvalidDataException>(() =>
                storage.SaveAsync(ext => ImagePathConvention.GetPortraitRelativePath("char-1", "bad", ext), badStream));
        }

        // Empty payload rejected
        await using (var emptyStream = new MemoryStream())
        {
            await Assert.ThrowsAsync<InvalidDataException>(() =>
                storage.SaveAsync(ext => ImagePathConvention.GetPortraitRelativePath("char-1", "empty", ext), emptyStream));
        }

        // Oversized payload rejected
        var oversized = new byte[128];
        Array.Copy(MinimalPng, oversized, MinimalPng.Length);
        await using (var bigStream = new MemoryStream(oversized))
        {
            await Assert.ThrowsAsync<InvalidDataException>(() =>
                storage.SaveAsync(ext => ImagePathConvention.GetPortraitRelativePath("char-1", "big", ext), bigStream));
        }

        // Path traversal rejected
        Assert.Throws<InvalidOperationException>(() => storage.ResolveFullPath("images/../althes.db"));
        Assert.Throws<InvalidOperationException>(() => storage.ResolveFullPath("outside/file.png"));
        Assert.Throws<InvalidOperationException>(() => storage.ResolveFullPath("C:/Windows/win.ini"));
        Assert.False(storage.TryGetFile("images/../../althes.db", out _, out _));
    }

    [Fact]
    public async Task LocalImageStorage_CopyAndDirectoryCleanup_WorkCleanly()
    {
        var storage = new LocalImageStorage(_imagesRoot);

        string libLocPath;
        await using (var s = new MemoryStream(MinimalPng))
            libLocPath = (await storage.SaveAsync(ext => ImagePathConvention.GetLocationImageRelativePath("loc-1", "ref", ext), s)).RelativePath;

        var copiedStoryLocPath = await storage.CopyAsync(
            libLocPath,
            ext => ImagePathConvention.GetStoryLocationImageRelativePath("s-1", "sloc-1", "copy", ext));

        Assert.Equal("images/stories/s-1/locations/sloc-1-copy.png", copiedStoryLocPath);
        Assert.True(storage.TryGetFile(copiedStoryLocPath!, out _, out _));

        // Add a scene image under chapters/
        string scenePath;
        await using (var s = new MemoryStream(MinimalJpeg))
            scenePath = (await storage.SaveAsync(ext => ImagePathConvention.GetSceneImageRelativePath("s-1", 1, "img-1", ext), s)).RelativePath;
        Assert.True(storage.TryGetFile(scenePath, out _, out _));

        // Resetting chapters removes scene image but keeps story location reference image
        storage.DeleteStoryChaptersDirectory("s-1");
        Assert.False(storage.TryGetFile(scenePath, out _, out _));
        Assert.True(storage.TryGetFile(copiedStoryLocPath!, out _, out _));

        // Deleting library location removes its folder but does NOT affect the isolated story copy
        storage.DeleteLocationDirectory("loc-1");
        Assert.False(storage.TryGetFile(libLocPath, out _, out _));
        Assert.True(storage.TryGetFile(copiedStoryLocPath!, out _, out _));

        // Deleting whole story removes everything under stories/s-1
        storage.DeleteStoryDirectory("s-1");
        Assert.False(storage.TryGetFile(copiedStoryLocPath!, out _, out _));
    }

    [Fact]
    public async Task Migration002_PersistsLocationReferences_PrimaryPortraits_AndSceneImageMetadata()
    {
        var repo = await CreateInitializedRepoAsync();
        // Idempotent re-run
        await new SqliteDatabaseInitializer(_connStr).InitializeAsync();

        // Character portraits: setting a second primary clears previous primary in same visual style
        await repo.SaveCharacterAsync(new Character { Id = "c1", Name = "Blanca" });
        await repo.SavePortraitAsync(new Portrait { Id = "p1", CharacterId = "c1", VisualStyle = "Realistic", FilePath = "images/portraits/c1/p1.png", IsPrimary = true });
        await repo.SavePortraitAsync(new Portrait { Id = "p2", CharacterId = "c1", VisualStyle = "Realistic", FilePath = "images/portraits/c1/p2.jpg", IsPrimary = true });

        var p1 = await repo.GetPortraitAsync("p1");
        var p2 = await repo.GetPortraitAsync("p2");
        Assert.NotNull(p1);
        Assert.NotNull(p2);
        Assert.False(p1.IsPrimary);
        Assert.True(p2.IsPrimary);

        // Location & StoryLocation reference_image_path round-trip
        var loc = new Location
        {
            Id = "loc-1",
            Name = "Salón Azul",
            Description = "Salón con ventanales.",
            ReferenceImagePath = "images/locations/loc-1/ref.jpg"
        };
        await repo.SaveLocationAsync(loc);
        var loadedLoc = await repo.GetLocationAsync("loc-1");
        Assert.Equal("images/locations/loc-1/ref.jpg", loadedLoc!.ReferenceImagePath);

        await repo.SaveStoryAsync(new Story { Id = "s1", Title = "Solaria", VisualStyle = "Realistic" });
        var sloc = new StoryLocation
        {
            Id = "sloc-1",
            StoryId = "s1",
            SourceLocationId = "loc-1",
            Name = "Salón Azul",
            ReferenceImagePath = "images/stories/s1/locations/sloc-1-abc.jpg",
            Discovered = true
        };
        await repo.SaveStoryLocationAsync(sloc);
        var loadedSloc = await repo.GetStoryLocationAsync("sloc-1");
        Assert.Equal("images/stories/s1/locations/sloc-1-abc.jpg", loadedSloc!.ReferenceImagePath);

        // StoryImage full M2 metadata + turn/chapter queries + status upsert + delete
        await repo.SaveChapterAsync(new Chapter { Id = "ch1", StoryId = "s1", Number = 1, Title = "Cap 1" });
        await repo.SaveTurnAsync(new Turn { Id = "t1", ChapterId = "ch1", TurnNumber = 1, PlayerText = "Miro alrededor.", NarratorText = "Blanca sonríe." });

        var pending = new StoryImage
        {
            Id = "img-1",
            StoryId = "s1",
            TurnId = "t1",
            FilePath = "images/stories/s1/chapters/001/img-1.png",
            VisualStyle = "Realistic",
            Status = ImageStatus.Pending
        };
        await repo.SaveImageAsync(pending);

        var ready = pending with
        {
            Prompt = "Candid cinematic photo of the woman from the first reference image...",
            Model = "flux2Klein_9b.safetensors",
            CastMemberIds = ["cast-1"],
            StoryLocationId = "sloc-1",
            Seed = 71001,
            WorkflowName = "flux2-klein-realistic",
            ReferenceImages = ["images/portraits/c1/p2.jpg", "images/stories/s1/locations/sloc-1-abc.jpg"],
            Width = 1152,
            Height = 768,
            UseNsfwLora = true,
            DurationMs = 188200,
            ErrorMessage = null,
            Status = ImageStatus.Ready
        };
        await repo.SaveImageAsync(ready);

        var loadedImg = await repo.GetImageAsync("img-1");
        Assert.NotNull(loadedImg);
        Assert.Equal(ImageStatus.Ready, loadedImg.Status);
        Assert.Equal("sloc-1", loadedImg.StoryLocationId);
        Assert.Equal(71001L, loadedImg.Seed);
        Assert.Equal("flux2-klein-realistic", loadedImg.WorkflowName);
        Assert.Equal(2, loadedImg.ReferenceImages.Count);
        Assert.Equal(1152, loadedImg.Width);
        Assert.Equal(768, loadedImg.Height);
        Assert.True(loadedImg.UseNsfwLora);
        Assert.Equal(188200L, loadedImg.DurationMs);

        Assert.Single(await repo.ListImagesByTurnAsync("t1"));
        Assert.Single(await repo.ListImagesByChapterAsync("ch1"));

        Assert.True(await repo.DeleteImageAsync("img-1"));
        Assert.Null(await repo.GetImageAsync("img-1"));
    }
}
