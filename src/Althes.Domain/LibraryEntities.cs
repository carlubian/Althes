namespace Althes.Domain;

public sealed record Character
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public bool IsProtagonist { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
    public string Personality { get; init; } = string.Empty;
    public string Preferences { get; init; } = string.Empty;
    public string WayOfSpeaking { get; init; } = string.Empty;
    /// <summary>Kept separate from personality for M2 image generation consistency.</summary>
    public string PhysicalAppearance { get; init; } = string.Empty;
    public IReadOnlyList<string> Tags { get; init; } = [];
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.UtcNow;
}

/// <summary>Portrait reference for character-consistent image generation.</summary>
public sealed record Portrait
{
    public required string Id { get; init; }
    public required string CharacterId { get; init; }
    public required string VisualStyle { get; init; }
    public required string FilePath { get; init; }
    public bool IsPrimary { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record Location
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Atmosphere { get; init; } = string.Empty;
    public string NotableElements { get; init; } = string.Empty;
    public IReadOnlyList<string> Tags { get; init; } = [];
    /// <summary>Relative path under &lt;data-root&gt;/images/ for the manually uploaded location reference photo.</summary>
    public string? ReferenceImagePath { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.UtcNow;
}
