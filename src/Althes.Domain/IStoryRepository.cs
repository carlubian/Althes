namespace Althes.Domain;

public interface IStoryRepository
{
    // Library
    Task SaveCharacterAsync(Character character, CancellationToken ct = default);
    Task<Character?> GetCharacterAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Character>> ListCharactersAsync(CancellationToken ct = default);
    Task<bool> DeleteCharacterAsync(string id, CancellationToken ct = default);
    Task SavePortraitAsync(Portrait portrait, CancellationToken ct = default);
    Task<Portrait?> GetPortraitAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Portrait>> ListPortraitsAsync(string characterId, CancellationToken ct = default);
    Task<bool> DeletePortraitAsync(string id, CancellationToken ct = default);
    Task SaveLocationAsync(Location location, CancellationToken ct = default);
    Task<Location?> GetLocationAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Location>> ListLocationsAsync(CancellationToken ct = default);
    Task<bool> DeleteLocationAsync(string id, CancellationToken ct = default);

    // Stories
    Task SaveStoryAsync(Story story, CancellationToken ct = default);
    Task<Story?> GetStoryAsync(string storyId, CancellationToken ct = default);
    Task<IReadOnlyList<Story>> ListStoriesAsync(CancellationToken ct = default);
    Task<bool> DeleteStoryAsync(string storyId, CancellationToken ct = default);

    // Cast & Story Locations
    Task SaveCastMemberAsync(CastMember castMember, CancellationToken ct = default);
    Task<CastMember?> GetCastMemberAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<CastMember>> ListCastMembersAsync(string storyId, bool includeMerged = false, CancellationToken ct = default);
    Task<bool> DeleteCastMemberAsync(string id, CancellationToken ct = default);
    Task SaveStoryLocationAsync(StoryLocation location, CancellationToken ct = default);
    Task<StoryLocation?> GetStoryLocationAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<StoryLocation>> ListStoryLocationsAsync(string storyId, CancellationToken ct = default);
    Task<bool> DeleteStoryLocationAsync(string id, CancellationToken ct = default);

    // Goals, Facts, Events, Conflicts
    Task SaveGoalAsync(Goal goal, CancellationToken ct = default);
    Task<Goal?> GetGoalAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Goal>> ListGoalsAsync(string storyId, CancellationToken ct = default);

    Task SaveFactAsync(Fact fact, CancellationToken ct = default);
    Task<Fact?> GetFactAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Fact>> ListFactsAsync(string storyId, bool activeOnly = false, CancellationToken ct = default);
    Task<IReadOnlyList<Fact>> SearchFactsFtsAsync(string storyId, string query, int limit = 25, CancellationToken ct = default);

    Task SaveEventAsync(StoryEvent storyEvent, CancellationToken ct = default);
    Task<IReadOnlyList<StoryEvent>> ListEventsAsync(string storyId, bool includeSecrets = false, CancellationToken ct = default);

    Task SaveConflictAsync(StoryConflict conflict, CancellationToken ct = default);
    Task<StoryConflict?> GetConflictAsync(string conflictId, CancellationToken ct = default);
    Task<IReadOnlyList<StoryConflict>> ListConflictsAsync(string storyId, bool includeHidden = true, CancellationToken ct = default);
    Task ResolveConflictAsync(string conflictId, ConflictResolutionStatus resolution, CancellationToken ct = default);

    // Chapters, Turns, Proposed Changes, Images
    Task SaveChapterAsync(Chapter chapter, CancellationToken ct = default);
    Task<Chapter?> GetChapterAsync(string chapterId, CancellationToken ct = default);
    Task<Chapter?> GetChapterByNumberAsync(string storyId, int number, CancellationToken ct = default);
    Task<IReadOnlyList<Chapter>> ListChaptersAsync(string storyId, CancellationToken ct = default);

    Task SaveTurnAsync(Turn turn, CancellationToken ct = default);
    Task<IReadOnlyList<Turn>> ListTurnsAsync(string chapterId, bool includeDiscarded = false, CancellationToken ct = default);

    Task SaveProposedChangesAsync(IEnumerable<ProposedChange> changes, CancellationToken ct = default);
    Task<IReadOnlyList<ProposedChange>> ListProposedChangesAsync(string chapterId, CancellationToken ct = default);

    Task SaveImageAsync(StoryImage image, CancellationToken ct = default);
    Task<StoryImage?> GetImageAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<StoryImage>> ListImagesAsync(string storyId, CancellationToken ct = default);
    Task<IReadOnlyList<StoryImage>> ListImagesByTurnAsync(string turnId, CancellationToken ct = default);
    Task<IReadOnlyList<StoryImage>> ListImagesByChapterAsync(string chapterId, CancellationToken ct = default);
    Task<bool> DeleteImageAsync(string id, CancellationToken ct = default);

    // Atomic chapter lifecycle
    Task ApplyChapterChangesAsync(
        string storyId,
        string chapterId,
        string chapterSummary,
        IReadOnlyList<ProposedChange> acceptedChanges,
        IReadOnlyList<StoryConflict> newConflicts,
        CancellationToken ct = default);

    Task ReopenLatestChapterAsync(string storyId, CancellationToken ct = default);
    Task<bool> ResetStoryAsync(string storyId, CancellationToken ct = default);
}
