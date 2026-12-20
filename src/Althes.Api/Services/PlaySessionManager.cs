using System.Collections.Concurrent;
using Althes.Api.Options;
using Althes.Domain;
using Althes.Session;
using Microsoft.Extensions.Options;

namespace Althes.Api.Services;

/// <summary>
/// Manages active in-memory chapter sessions and pending end-of-chapter review drafts per story,
/// synchronizing concurrent operations on the same story while rebuilding state seamlessly from SQLite.
/// </summary>
public sealed class PlaySessionManager
{
    private readonly ChapterSessionEngine _engine;
    private readonly IStoryRepository _repo;
    private readonly IOptions<AlthesApiOptions> _options;

    private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ChapterSessionState> _sessions = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ChapterReviewDraft> _reviewDrafts = new(StringComparer.Ordinal);

    public PlaySessionManager(
        ChapterSessionEngine engine,
        IStoryRepository repo,
        IOptions<AlthesApiOptions> options)
    {
        _engine = engine;
        _repo = repo;
        _options = options;
    }

    public Althes.Session.SessionOptions CreateSessionOptions()
    {
        var cfg = _options.Value;
        return new Althes.Session.SessionOptions
        {
            Model = cfg.DefaultModel,
            NarrationRepeatPenalty = cfg.NarrationRepeatPenalty,
            NarrationMaxTokens = cfg.NarrationMaxTokens,
            EnableThinkingForNarration = false,
            EnableThinkingForStructured = cfg.EnableThinkingForStructured
        };
    }

    public SemaphoreSlim GetStoryLock(string storyId)
        => _locks.GetOrAdd(storyId, _ => new SemaphoreSlim(1, 1));

    public async Task<ChapterSessionState?> GetOpenSessionAsync(string storyId, CancellationToken ct = default)
    {
        if (_sessions.TryGetValue(storyId, out var cached) && cached.Chapter.Status == ChapterStatus.Open)
        {
            // Verify chapter is still open in SQLite (in case Manage Story or reopen modified state)
            var dbChapter = await _repo.GetChapterAsync(cached.Chapter.Id, ct);
            if (dbChapter is not null && dbChapter.Status == ChapterStatus.Open)
            {
                cached.Chapter = dbChapter;
                return cached;
            }
            _sessions.TryRemove(storyId, out _);
            _reviewDrafts.TryRemove(storyId, out _);
        }

        var chapters = await _repo.ListChaptersAsync(storyId, ct);
        var openChapter = chapters
            .Where(c => c.Status == ChapterStatus.Open)
            .OrderByDescending(c => c.Number)
            .FirstOrDefault();

        if (openChapter is null)
            return null;

        var session = await _engine.OpenOrResumeChapterAsync(
            storyId,
            CreateSessionOptions(),
            generateOpeningScene: false,
            ct: ct);

        _sessions[storyId] = session;
        return session;
    }

    public void SetSession(string storyId, ChapterSessionState session)
    {
        _sessions[storyId] = session;
    }

    public void InvalidateStory(string storyId)
    {
        _sessions.TryRemove(storyId, out _);
        _reviewDrafts.TryRemove(storyId, out _);
    }

    public void SetReviewDraft(string storyId, ChapterReviewDraft draft)
    {
        _reviewDrafts[storyId] = draft;
    }

    public ChapterReviewDraft? GetReviewDraft(string storyId)
    {
        return _reviewDrafts.TryGetValue(storyId, out var draft) ? draft : null;
    }

    public void ClearReviewDraft(string storyId)
    {
        _reviewDrafts.TryRemove(storyId, out _);
    }
}
