using System.Text.Json;
using Althes.Domain;
using Microsoft.Data.Sqlite;

namespace Althes.Persistence;

public sealed class SqliteStoryRepository : IStoryRepository
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private readonly string _connectionString;

    public SqliteStoryRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private async Task<SqliteConnection> OpenConnectionAsync(CancellationToken ct)
    {
        var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);
        await using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        await pragma.ExecuteNonQueryAsync(ct);
        return conn;
    }

    // ==========================================
    // Library
    // ==========================================

    public async Task SaveCharacterAsync(Character c, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO characters (id, name, is_protagonist, short_description, personality, preferences, way_of_speaking, physical_appearance, tags_json, created_at, updated_at)
            VALUES ($id, $name, $prot, $short, $pers, $pref, $speak, $phys, $tags, $created, $updated)
            ON CONFLICT(id) DO UPDATE SET
                name = excluded.name,
                is_protagonist = excluded.is_protagonist,
                short_description = excluded.short_description,
                personality = excluded.personality,
                preferences = excluded.preferences,
                way_of_speaking = excluded.way_of_speaking,
                physical_appearance = excluded.physical_appearance,
                tags_json = excluded.tags_json,
                updated_at = excluded.updated_at;
            """;
        cmd.Parameters.AddWithValue("$id", c.Id);
        cmd.Parameters.AddWithValue("$name", c.Name);
        cmd.Parameters.AddWithValue("$prot", c.IsProtagonist ? 1 : 0);
        cmd.Parameters.AddWithValue("$short", c.ShortDescription);
        cmd.Parameters.AddWithValue("$pers", c.Personality);
        cmd.Parameters.AddWithValue("$pref", c.Preferences);
        cmd.Parameters.AddWithValue("$speak", c.WayOfSpeaking);
        cmd.Parameters.AddWithValue("$phys", c.PhysicalAppearance);
        cmd.Parameters.AddWithValue("$tags", JsonSerializer.Serialize(c.Tags, JsonOpts));
        cmd.Parameters.AddWithValue("$created", c.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$updated", c.UpdatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<Character?> GetCharacterAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, name, is_protagonist, short_description, personality, preferences, way_of_speaking, physical_appearance, tags_json, created_at, updated_at FROM characters WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadCharacter(r) : null;
    }

    public async Task<IReadOnlyList<Character>> ListCharactersAsync(CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, name, is_protagonist, short_description, personality, preferences, way_of_speaking, physical_appearance, tags_json, created_at, updated_at FROM characters ORDER BY name;";
        var list = new List<Character>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadCharacter(r));
        return list;
    }

    public async Task<bool> DeleteCharacterAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM characters WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task SavePortraitAsync(Portrait p, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct);

        if (p.IsPrimary)
        {
            await using var clearPrimary = conn.CreateCommand();
            clearPrimary.Transaction = tx;
            clearPrimary.CommandText = "UPDATE portraits SET is_primary = 0 WHERE character_id = $cid AND visual_style = $style AND id != $id;";
            clearPrimary.Parameters.AddWithValue("$cid", p.CharacterId);
            clearPrimary.Parameters.AddWithValue("$style", p.VisualStyle);
            clearPrimary.Parameters.AddWithValue("$id", p.Id);
            await clearPrimary.ExecuteNonQueryAsync(ct);
        }

        await using (var cmd = conn.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = """
                INSERT INTO portraits (id, character_id, visual_style, file_path, is_primary, created_at)
                VALUES ($id, $cid, $style, $path, $prim, $created)
                ON CONFLICT(id) DO UPDATE SET
                    visual_style = excluded.visual_style,
                    file_path = excluded.file_path,
                    is_primary = excluded.is_primary;
                """;
            cmd.Parameters.AddWithValue("$id", p.Id);
            cmd.Parameters.AddWithValue("$cid", p.CharacterId);
            cmd.Parameters.AddWithValue("$style", p.VisualStyle);
            cmd.Parameters.AddWithValue("$path", p.FilePath);
            cmd.Parameters.AddWithValue("$prim", p.IsPrimary ? 1 : 0);
            cmd.Parameters.AddWithValue("$created", p.CreatedAt.ToString("O"));
            await cmd.ExecuteNonQueryAsync(ct);
        }

        await tx.CommitAsync(ct);
    }

    public async Task<Portrait?> GetPortraitAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, character_id, visual_style, file_path, is_primary, created_at FROM portraits WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadPortrait(r) : null;
    }

    public async Task<IReadOnlyList<Portrait>> ListPortraitsAsync(string characterId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, character_id, visual_style, file_path, is_primary, created_at FROM portraits WHERE character_id = $cid ORDER BY is_primary DESC, visual_style, created_at;";
        cmd.Parameters.AddWithValue("$cid", characterId);
        var list = new List<Portrait>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadPortrait(r));
        return list;
    }

    public async Task<bool> DeletePortraitAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM portraits WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task SaveLocationAsync(Location loc, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO locations (id, name, description, atmosphere, notable_elements, tags_json, reference_image_path, created_at, updated_at)
            VALUES ($id, $name, $desc, $atm, $not, $tags, $refImg, $created, $updated)
            ON CONFLICT(id) DO UPDATE SET
                name = excluded.name,
                description = excluded.description,
                atmosphere = excluded.atmosphere,
                notable_elements = excluded.notable_elements,
                tags_json = excluded.tags_json,
                reference_image_path = excluded.reference_image_path,
                updated_at = excluded.updated_at;
            """;
        cmd.Parameters.AddWithValue("$id", loc.Id);
        cmd.Parameters.AddWithValue("$name", loc.Name);
        cmd.Parameters.AddWithValue("$desc", loc.Description);
        cmd.Parameters.AddWithValue("$atm", loc.Atmosphere);
        cmd.Parameters.AddWithValue("$not", loc.NotableElements);
        cmd.Parameters.AddWithValue("$tags", JsonSerializer.Serialize(loc.Tags, JsonOpts));
        cmd.Parameters.AddWithValue("$refImg", (object?)loc.ReferenceImagePath ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$created", loc.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$updated", loc.UpdatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<Location?> GetLocationAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, name, description, atmosphere, notable_elements, tags_json, reference_image_path, created_at, updated_at FROM locations WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadLocation(r) : null;
    }

    public async Task<IReadOnlyList<Location>> ListLocationsAsync(CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, name, description, atmosphere, notable_elements, tags_json, reference_image_path, created_at, updated_at FROM locations ORDER BY name;";
        var list = new List<Location>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadLocation(r));
        return list;
    }

    // ==========================================
    // Stories
    // ==========================================

    public async Task SaveStoryAsync(Story s, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO stories (id, title, premise, tone, language, visual_style, narrator_rules, content_limits, model_config_json, created_at, updated_at)
            VALUES ($id, $title, $premise, $tone, $lang, $vis, $rules, $limits, $mcfg, $created, $updated)
            ON CONFLICT(id) DO UPDATE SET
                title = excluded.title,
                premise = excluded.premise,
                tone = excluded.tone,
                language = excluded.language,
                visual_style = excluded.visual_style,
                narrator_rules = excluded.narrator_rules,
                content_limits = excluded.content_limits,
                model_config_json = excluded.model_config_json,
                updated_at = excluded.updated_at;
            """;
        cmd.Parameters.AddWithValue("$id", s.Id);
        cmd.Parameters.AddWithValue("$title", s.Title);
        cmd.Parameters.AddWithValue("$premise", s.Premise);
        cmd.Parameters.AddWithValue("$tone", s.Tone);
        cmd.Parameters.AddWithValue("$lang", s.Language);
        cmd.Parameters.AddWithValue("$vis", s.VisualStyle);
        cmd.Parameters.AddWithValue("$rules", s.NarratorRules);
        cmd.Parameters.AddWithValue("$limits", s.ContentLimits);
        cmd.Parameters.AddWithValue("$mcfg", s.ModelConfigJson);
        cmd.Parameters.AddWithValue("$created", s.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$updated", s.UpdatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<Story?> GetStoryAsync(string storyId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, title, premise, tone, language, visual_style, narrator_rules, content_limits, model_config_json, created_at, updated_at FROM stories WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", storyId);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadStory(r) : null;
    }

    public async Task<IReadOnlyList<Story>> ListStoriesAsync(CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, title, premise, tone, language, visual_style, narrator_rules, content_limits, model_config_json, created_at, updated_at FROM stories ORDER BY updated_at DESC;";
        var list = new List<Story>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadStory(r));
        return list;
    }

    // ==========================================
    // Cast & Story Locations
    // ==========================================

    public async Task SaveCastMemberAsync(CastMember cm, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await UpsertCastMemberAsync(conn, null, cm, ct);
    }

    private static async Task UpsertCastMemberAsync(SqliteConnection conn, SqliteTransaction? tx, CastMember cm, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            INSERT INTO cast_members (id, story_id, source_character_id, name, role, status, current_location_id, short_description, personality, preferences, way_of_speaking, physical_appearance, merged_into_cast_member_id, edited_by_user, created_at, updated_at)
            VALUES ($id, $sid, $src, $name, $role, $status, $loc, $short, $pers, $pref, $speak, $phys, $merged, $edited, $created, $updated)
            ON CONFLICT(id) DO UPDATE SET
                name = excluded.name,
                role = excluded.role,
                status = excluded.status,
                current_location_id = excluded.current_location_id,
                short_description = excluded.short_description,
                personality = excluded.personality,
                preferences = excluded.preferences,
                way_of_speaking = excluded.way_of_speaking,
                physical_appearance = excluded.physical_appearance,
                merged_into_cast_member_id = excluded.merged_into_cast_member_id,
                edited_by_user = excluded.edited_by_user,
                updated_at = excluded.updated_at;
            """;
        cmd.Parameters.AddWithValue("$id", cm.Id);
        cmd.Parameters.AddWithValue("$sid", cm.StoryId);
        cmd.Parameters.AddWithValue("$src", (object?)cm.SourceCharacterId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$name", cm.Name);
        cmd.Parameters.AddWithValue("$role", cm.Role.ToString());
        cmd.Parameters.AddWithValue("$status", cm.Status.ToString());
        cmd.Parameters.AddWithValue("$loc", (object?)cm.CurrentLocationId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$short", cm.ShortDescription);
        cmd.Parameters.AddWithValue("$pers", cm.Personality);
        cmd.Parameters.AddWithValue("$pref", cm.Preferences);
        cmd.Parameters.AddWithValue("$speak", cm.WayOfSpeaking);
        cmd.Parameters.AddWithValue("$phys", cm.PhysicalAppearance);
        cmd.Parameters.AddWithValue("$merged", (object?)cm.MergedIntoCastMemberId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$edited", cm.EditedByUser ? 1 : 0);
        cmd.Parameters.AddWithValue("$created", cm.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$updated", cm.UpdatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<CastMember?> GetCastMemberAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, source_character_id, name, role, status, current_location_id, short_description, personality, preferences, way_of_speaking, physical_appearance, merged_into_cast_member_id, edited_by_user, created_at, updated_at FROM cast_members WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadCastMember(r) : null;
    }

    public async Task<IReadOnlyList<CastMember>> ListCastMembersAsync(string storyId, bool includeMerged = false, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = includeMerged
            ? "SELECT id, story_id, source_character_id, name, role, status, current_location_id, short_description, personality, preferences, way_of_speaking, physical_appearance, merged_into_cast_member_id, edited_by_user, created_at, updated_at FROM cast_members WHERE story_id = $sid ORDER BY role, name;"
            : "SELECT id, story_id, source_character_id, name, role, status, current_location_id, short_description, personality, preferences, way_of_speaking, physical_appearance, merged_into_cast_member_id, edited_by_user, created_at, updated_at FROM cast_members WHERE story_id = $sid AND merged_into_cast_member_id IS NULL ORDER BY role, name;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        var list = new List<CastMember>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadCastMember(r));
        return list;
    }

    public async Task SaveStoryLocationAsync(StoryLocation loc, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await UpsertStoryLocationAsync(conn, null, loc, ct);
    }

    private static async Task UpsertStoryLocationAsync(SqliteConnection conn, SqliteTransaction? tx, StoryLocation loc, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            INSERT INTO story_locations (id, story_id, source_location_id, name, description, atmosphere, notable_elements, reference_image_path, discovered, edited_by_user, created_at, updated_at)
            VALUES ($id, $sid, $src, $name, $desc, $atm, $not, $refImg, $disc, $edited, $created, $updated)
            ON CONFLICT(id) DO UPDATE SET
                name = excluded.name,
                description = excluded.description,
                atmosphere = excluded.atmosphere,
                notable_elements = excluded.notable_elements,
                reference_image_path = excluded.reference_image_path,
                discovered = excluded.discovered,
                edited_by_user = excluded.edited_by_user,
                updated_at = excluded.updated_at;
            """;
        cmd.Parameters.AddWithValue("$id", loc.Id);
        cmd.Parameters.AddWithValue("$sid", loc.StoryId);
        cmd.Parameters.AddWithValue("$src", (object?)loc.SourceLocationId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$name", loc.Name);
        cmd.Parameters.AddWithValue("$desc", loc.Description);
        cmd.Parameters.AddWithValue("$atm", loc.Atmosphere);
        cmd.Parameters.AddWithValue("$not", loc.NotableElements);
        cmd.Parameters.AddWithValue("$refImg", (object?)loc.ReferenceImagePath ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$disc", loc.Discovered ? 1 : 0);
        cmd.Parameters.AddWithValue("$edited", loc.EditedByUser ? 1 : 0);
        cmd.Parameters.AddWithValue("$created", loc.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$updated", loc.UpdatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<StoryLocation?> GetStoryLocationAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, source_location_id, name, description, atmosphere, notable_elements, reference_image_path, discovered, edited_by_user, created_at, updated_at FROM story_locations WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadStoryLocation(r) : null;
    }

    public async Task<IReadOnlyList<StoryLocation>> ListStoryLocationsAsync(string storyId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, source_location_id, name, description, atmosphere, notable_elements, reference_image_path, discovered, edited_by_user, created_at, updated_at FROM story_locations WHERE story_id = $sid ORDER BY name;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        var list = new List<StoryLocation>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadStoryLocation(r));
        return list;
    }

    // ==========================================
    // Goals, Facts, Events, Conflicts
    // ==========================================

    public async Task SaveGoalAsync(Goal g, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await UpsertGoalAsync(conn, null, g, ct);
    }

    private static async Task UpsertGoalAsync(SqliteConnection conn, SqliteTransaction? tx, Goal g, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            INSERT INTO goals (id, story_id, level, parent_goal_id, text, status, postpone_reason, resume_hint, postponed_at_chapter, achieved_event_id, replaced_by_goal_id, close_reason, edited_by_user, created_at, updated_at)
            VALUES ($id, $sid, $lvl, $parent, $text, $status, $preason, $rhint, $pchap, $aev, $rgoal, $creason, $edited, $created, $updated)
            ON CONFLICT(id) DO UPDATE SET
                level = excluded.level,
                parent_goal_id = excluded.parent_goal_id,
                text = excluded.text,
                status = excluded.status,
                postpone_reason = excluded.postpone_reason,
                resume_hint = excluded.resume_hint,
                postponed_at_chapter = excluded.postponed_at_chapter,
                achieved_event_id = excluded.achieved_event_id,
                replaced_by_goal_id = excluded.replaced_by_goal_id,
                close_reason = excluded.close_reason,
                edited_by_user = excluded.edited_by_user,
                updated_at = excluded.updated_at;
            """;
        cmd.Parameters.AddWithValue("$id", g.Id);
        cmd.Parameters.AddWithValue("$sid", g.StoryId);
        cmd.Parameters.AddWithValue("$lvl", g.Level.ToString());
        cmd.Parameters.AddWithValue("$parent", (object?)g.ParentGoalId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$text", g.Text);
        cmd.Parameters.AddWithValue("$status", g.Status.ToString());
        cmd.Parameters.AddWithValue("$preason", (object?)g.PostponeReason ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$rhint", (object?)g.ResumeHint ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$pchap", (object?)g.PostponedAtChapter ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$aev", (object?)g.AchievedEventId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$rgoal", (object?)g.ReplacedByGoalId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$creason", (object?)g.CloseReason ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$edited", g.EditedByUser ? 1 : 0);
        cmd.Parameters.AddWithValue("$created", g.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$updated", g.UpdatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<Goal?> GetGoalAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, level, parent_goal_id, text, status, postpone_reason, resume_hint, postponed_at_chapter, achieved_event_id, replaced_by_goal_id, close_reason, edited_by_user, created_at, updated_at FROM goals WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadGoal(r) : null;
    }

    public async Task<IReadOnlyList<Goal>> ListGoalsAsync(string storyId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, level, parent_goal_id, text, status, postpone_reason, resume_hint, postponed_at_chapter, achieved_event_id, replaced_by_goal_id, close_reason, edited_by_user, created_at, updated_at FROM goals WHERE story_id = $sid ORDER BY level, created_at;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        var list = new List<Goal>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadGoal(r));
        return list;
    }

    public async Task SaveFactAsync(Fact fact, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct);
        await UpsertFactAsync(conn, tx, fact, ct);
        await tx.CommitAsync(ct);
    }

    private static async Task UpsertFactAsync(SqliteConnection conn, SqliteTransaction tx, Fact f, CancellationToken ct)
    {
        await using (var cmd = conn.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = """
                INSERT INTO facts (id, story_id, text, category, importance, is_pinned, is_secret, status, replaced_by_fact_id, source_chapter_id, source_chapter_number, source_turn_number, edited_by_user, created_at)
                VALUES ($id, $sid, $text, $cat, $imp, $pin, $sec, $status, $repl, $scid, $scnum, $stnum, $edited, $created)
                ON CONFLICT(id) DO UPDATE SET
                    text = excluded.text,
                    category = excluded.category,
                    importance = excluded.importance,
                    is_pinned = excluded.is_pinned,
                    is_secret = excluded.is_secret,
                    status = excluded.status,
                    replaced_by_fact_id = excluded.replaced_by_fact_id,
                    edited_by_user = excluded.edited_by_user;
                """;
            cmd.Parameters.AddWithValue("$id", f.Id);
            cmd.Parameters.AddWithValue("$sid", f.StoryId);
            cmd.Parameters.AddWithValue("$text", f.Text);
            cmd.Parameters.AddWithValue("$cat", f.Category.ToString());
            cmd.Parameters.AddWithValue("$imp", f.Importance.ToString());
            cmd.Parameters.AddWithValue("$pin", f.IsPinned ? 1 : 0);
            cmd.Parameters.AddWithValue("$sec", f.IsSecret ? 1 : 0);
            cmd.Parameters.AddWithValue("$status", f.Status.ToString());
            cmd.Parameters.AddWithValue("$repl", (object?)f.ReplacedByFactId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$scid", (object?)f.SourceChapterId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$scnum", f.SourceChapterNumber);
            cmd.Parameters.AddWithValue("$stnum", f.SourceTurnNumber);
            cmd.Parameters.AddWithValue("$edited", f.EditedByUser ? 1 : 0);
            cmd.Parameters.AddWithValue("$created", f.CreatedAt.ToString("O"));
            await cmd.ExecuteNonQueryAsync(ct);
        }

        await using (var del = conn.CreateCommand())
        {
            del.Transaction = tx;
            del.CommandText = "DELETE FROM fact_subjects WHERE fact_id = $fid;";
            del.Parameters.AddWithValue("$fid", f.Id);
            await del.ExecuteNonQueryAsync(ct);
        }

        foreach (var subj in f.Subjects.Distinct())
        {
            await using var ins = conn.CreateCommand();
            ins.Transaction = tx;
            ins.CommandText = "INSERT OR IGNORE INTO fact_subjects (fact_id, subject_kind, subject_id) VALUES ($fid, $kind, $sid);";
            ins.Parameters.AddWithValue("$fid", f.Id);
            ins.Parameters.AddWithValue("$kind", subj.Kind.ToString());
            ins.Parameters.AddWithValue("$sid", subj.SubjectId);
            await ins.ExecuteNonQueryAsync(ct);
        }
    }

    public async Task<Fact?> GetFactAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, text, category, importance, is_pinned, is_secret, status, replaced_by_fact_id, source_chapter_id, source_chapter_number, source_turn_number, edited_by_user, created_at FROM facts WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        var fact = ReadFact(r);
        await r.CloseAsync();
        var subjects = await LoadFactSubjectsAsync(conn, [fact.Id], ct);
        return fact with { Subjects = subjects.GetValueOrDefault(fact.Id, []) };
    }

    public async Task<IReadOnlyList<Fact>> ListFactsAsync(string storyId, bool activeOnly = false, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = activeOnly
            ? "SELECT id, story_id, text, category, importance, is_pinned, is_secret, status, replaced_by_fact_id, source_chapter_id, source_chapter_number, source_turn_number, edited_by_user, created_at FROM facts WHERE story_id = $sid AND status = 'Active' ORDER BY source_chapter_number, source_turn_number, id;"
            : "SELECT id, story_id, text, category, importance, is_pinned, is_secret, status, replaced_by_fact_id, source_chapter_id, source_chapter_number, source_turn_number, edited_by_user, created_at FROM facts WHERE story_id = $sid ORDER BY source_chapter_number, source_turn_number, id;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        var raw = new List<Fact>();
        await using (var r = await cmd.ExecuteReaderAsync(ct))
        {
            while (await r.ReadAsync(ct)) raw.Add(ReadFact(r));
        }

        if (raw.Count == 0) return raw;
        var subjects = await LoadFactSubjectsAsync(conn, raw.Select(f => f.Id).ToList(), ct);
        return raw.Select(f => f with { Subjects = subjects.GetValueOrDefault(f.Id, []) }).ToList();
    }

    public async Task<IReadOnlyList<Fact>> SearchFactsFtsAsync(string storyId, string query, int limit = 25, CancellationToken ct = default)
    {
        var sanitized = SanitizeFtsQuery(query);
        if (string.IsNullOrWhiteSpace(sanitized))
            return [];

        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT f.id, f.story_id, f.text, f.category, f.importance, f.is_pinned, f.is_secret, f.status, f.replaced_by_fact_id, f.source_chapter_id, f.source_chapter_number, f.source_turn_number, f.edited_by_user, f.created_at
            FROM facts_fts fts
            JOIN facts f ON f.id = fts.fact_id
            WHERE fts.story_id = $sid AND f.status = 'Active' AND facts_fts MATCH $q
            ORDER BY bm25(facts_fts)
            LIMIT $lim;
            """;
        cmd.Parameters.AddWithValue("$sid", storyId);
        cmd.Parameters.AddWithValue("$q", sanitized);
        cmd.Parameters.AddWithValue("$lim", limit);

        var raw = new List<Fact>();
        await using (var r = await cmd.ExecuteReaderAsync(ct))
        {
            while (await r.ReadAsync(ct)) raw.Add(ReadFact(r));
        }

        if (raw.Count == 0) return raw;
        var subjects = await LoadFactSubjectsAsync(conn, raw.Select(f => f.Id).ToList(), ct);
        return raw.Select(f => f with { Subjects = subjects.GetValueOrDefault(f.Id, []) }).ToList();
    }

    public async Task SaveEventAsync(StoryEvent ev, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct);
        await UpsertEventAsync(conn, tx, ev, ct);
        await tx.CommitAsync(ct);
    }

    private static async Task UpsertEventAsync(SqliteConnection conn, SqliteTransaction tx, StoryEvent ev, CancellationToken ct)
    {
        await using (var cmd = conn.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = """
                INSERT INTO events (id, story_id, text, importance, is_secret, source_chapter_id, source_chapter_number, source_turn_number, created_at)
                VALUES ($id, $sid, $text, $imp, $sec, $scid, $scnum, $stnum, $created)
                ON CONFLICT(id) DO UPDATE SET
                    text = excluded.text,
                    importance = excluded.importance,
                    is_secret = excluded.is_secret;
                """;
            cmd.Parameters.AddWithValue("$id", ev.Id);
            cmd.Parameters.AddWithValue("$sid", ev.StoryId);
            cmd.Parameters.AddWithValue("$text", ev.Text);
            cmd.Parameters.AddWithValue("$imp", ev.Importance.ToString());
            cmd.Parameters.AddWithValue("$sec", ev.IsSecret ? 1 : 0);
            cmd.Parameters.AddWithValue("$scid", (object?)ev.SourceChapterId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$scnum", ev.SourceChapterNumber);
            cmd.Parameters.AddWithValue("$stnum", ev.SourceTurnNumber);
            cmd.Parameters.AddWithValue("$created", ev.CreatedAt.ToString("O"));
            await cmd.ExecuteNonQueryAsync(ct);
        }

        await using (var del = conn.CreateCommand())
        {
            del.Transaction = tx;
            del.CommandText = "DELETE FROM event_subjects WHERE event_id = $eid;";
            del.Parameters.AddWithValue("$eid", ev.Id);
            await del.ExecuteNonQueryAsync(ct);
        }

        foreach (var subj in ev.Subjects.Distinct())
        {
            await using var ins = conn.CreateCommand();
            ins.Transaction = tx;
            ins.CommandText = "INSERT OR IGNORE INTO event_subjects (event_id, subject_kind, subject_id) VALUES ($eid, $kind, $sid);";
            ins.Parameters.AddWithValue("$eid", ev.Id);
            ins.Parameters.AddWithValue("$kind", subj.Kind.ToString());
            ins.Parameters.AddWithValue("$sid", subj.SubjectId);
            await ins.ExecuteNonQueryAsync(ct);
        }
    }

    public async Task<IReadOnlyList<StoryEvent>> ListEventsAsync(string storyId, bool includeSecrets = false, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = includeSecrets
            ? "SELECT id, story_id, text, importance, is_secret, source_chapter_id, source_chapter_number, source_turn_number, created_at FROM events WHERE story_id = $sid ORDER BY source_chapter_number, source_turn_number, id;"
            : "SELECT id, story_id, text, importance, is_secret, source_chapter_id, source_chapter_number, source_turn_number, created_at FROM events WHERE story_id = $sid AND is_secret = 0 ORDER BY source_chapter_number, source_turn_number, id;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        var raw = new List<StoryEvent>();
        await using (var r = await cmd.ExecuteReaderAsync(ct))
        {
            while (await r.ReadAsync(ct))
            {
                raw.Add(new StoryEvent
                {
                    Id = r.GetString(0),
                    StoryId = r.GetString(1),
                    Text = r.GetString(2),
                    Importance = Enum.Parse<Importance>(r.GetString(3)),
                    IsSecret = r.GetInt32(4) != 0,
                    SourceChapterId = r.IsDBNull(5) ? null : r.GetString(5),
                    SourceChapterNumber = r.GetInt32(6),
                    SourceTurnNumber = r.GetInt32(7),
                    CreatedAt = DateTimeOffset.Parse(r.GetString(8))
                });
            }
        }
        return raw;
    }

    public async Task SaveConflictAsync(StoryConflict c, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await InsertConflictAsync(conn, null, c, ct);
    }

    private static async Task InsertConflictAsync(SqliteConnection conn, SqliteTransaction? tx, StoryConflict c, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            INSERT INTO story_conflicts (id, story_id, chapter_id, proposed_change_id, existing_fact_id, proposed_text, conflict_reason, is_hidden, resolution_status, created_at, resolved_at)
            VALUES ($id, $sid, $cid, $pcid, $efid, $ptxt, $reason, $hid, $res, $created, $resolved)
            ON CONFLICT(id) DO UPDATE SET
                resolution_status = excluded.resolution_status,
                resolved_at = excluded.resolved_at;
            """;
        cmd.Parameters.AddWithValue("$id", c.Id);
        cmd.Parameters.AddWithValue("$sid", c.StoryId);
        cmd.Parameters.AddWithValue("$cid", c.ChapterId);
        cmd.Parameters.AddWithValue("$pcid", c.ProposedChangeId);
        cmd.Parameters.AddWithValue("$efid", c.ExistingFactId);
        cmd.Parameters.AddWithValue("$ptxt", c.ProposedText);
        cmd.Parameters.AddWithValue("$reason", c.ConflictReason);
        cmd.Parameters.AddWithValue("$hid", c.IsHidden ? 1 : 0);
        cmd.Parameters.AddWithValue("$res", c.ResolutionStatus.ToString());
        cmd.Parameters.AddWithValue("$created", c.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$resolved", (object?)c.ResolvedAt?.ToString("O") ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<IReadOnlyList<StoryConflict>> ListConflictsAsync(string storyId, bool includeHidden = true, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = includeHidden
            ? "SELECT id, story_id, chapter_id, proposed_change_id, existing_fact_id, proposed_text, conflict_reason, is_hidden, resolution_status, created_at, resolved_at FROM story_conflicts WHERE story_id = $sid ORDER BY created_at;"
            : "SELECT id, story_id, chapter_id, proposed_change_id, existing_fact_id, proposed_text, conflict_reason, is_hidden, resolution_status, created_at, resolved_at FROM story_conflicts WHERE story_id = $sid AND is_hidden = 0 ORDER BY created_at;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        var list = new List<StoryConflict>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            list.Add(new StoryConflict
            {
                Id = r.GetString(0),
                StoryId = r.GetString(1),
                ChapterId = r.GetString(2),
                ProposedChangeId = r.GetString(3),
                ExistingFactId = r.GetString(4),
                ProposedText = r.GetString(5),
                ConflictReason = r.GetString(6),
                IsHidden = r.GetInt32(7) != 0,
                ResolutionStatus = Enum.Parse<ConflictResolutionStatus>(r.GetString(8)),
                CreatedAt = DateTimeOffset.Parse(r.GetString(9)),
                ResolvedAt = r.IsDBNull(10) ? null : DateTimeOffset.Parse(r.GetString(10))
            });
        }
        return list;
    }

    public async Task ResolveConflictAsync(string conflictId, ConflictResolutionStatus resolution, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE story_conflicts SET resolution_status = $res, resolved_at = $at WHERE id = $id;";
        cmd.Parameters.AddWithValue("$res", resolution.ToString());
        cmd.Parameters.AddWithValue("$at", DateTimeOffset.UtcNow.ToString("O"));
        cmd.Parameters.AddWithValue("$id", conflictId);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<StoryConflict?> GetConflictAsync(string conflictId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, chapter_id, proposed_change_id, existing_fact_id, proposed_text, conflict_reason, is_hidden, resolution_status, created_at, resolved_at FROM story_conflicts WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", conflictId);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        return new StoryConflict
        {
            Id = r.GetString(0),
            StoryId = r.GetString(1),
            ChapterId = r.GetString(2),
            ProposedChangeId = r.GetString(3),
            ExistingFactId = r.GetString(4),
            ProposedText = r.GetString(5),
            ConflictReason = r.GetString(6),
            IsHidden = r.GetInt32(7) != 0,
            ResolutionStatus = Enum.Parse<ConflictResolutionStatus>(r.GetString(8)),
            CreatedAt = DateTimeOffset.Parse(r.GetString(9)),
            ResolvedAt = r.IsDBNull(10) ? null : DateTimeOffset.Parse(r.GetString(10))
        };
    }

    public async Task<bool> DeleteLocationAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM locations WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> DeleteStoryAsync(string storyId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM stories WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", storyId);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> DeleteCastMemberAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM cast_members WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> DeleteStoryLocationAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM story_locations WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    // ==========================================
    // Chapters, Turns, Proposed Changes, Images
    // ==========================================

    public async Task SaveChapterAsync(Chapter c, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO chapters (id, story_id, number, title, status, opening_situation, summary, memory_selection_json, story_so_far_text, created_at, closed_at)
            VALUES ($id, $sid, $num, $title, $status, $open, $sum, $mem, $ssf, $created, $closed)
            ON CONFLICT(id) DO UPDATE SET
                title = excluded.title,
                status = excluded.status,
                opening_situation = excluded.opening_situation,
                summary = excluded.summary,
                memory_selection_json = excluded.memory_selection_json,
                story_so_far_text = excluded.story_so_far_text,
                closed_at = excluded.closed_at;
            """;
        cmd.Parameters.AddWithValue("$id", c.Id);
        cmd.Parameters.AddWithValue("$sid", c.StoryId);
        cmd.Parameters.AddWithValue("$num", c.Number);
        cmd.Parameters.AddWithValue("$title", c.Title);
        cmd.Parameters.AddWithValue("$status", c.Status.ToString());
        cmd.Parameters.AddWithValue("$open", c.OpeningSituation);
        cmd.Parameters.AddWithValue("$sum", c.Summary);
        cmd.Parameters.AddWithValue("$mem", (object?)c.MemorySelectionJson ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$ssf", (object?)c.StorySoFarText ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$created", c.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$closed", (object?)c.ClosedAt?.ToString("O") ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<Chapter?> GetChapterAsync(string chapterId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, number, title, status, opening_situation, summary, memory_selection_json, story_so_far_text, created_at, closed_at FROM chapters WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", chapterId);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadChapter(r) : null;
    }

    public async Task<Chapter?> GetChapterByNumberAsync(string storyId, int number, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, number, title, status, opening_situation, summary, memory_selection_json, story_so_far_text, created_at, closed_at FROM chapters WHERE story_id = $sid AND number = $num;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        cmd.Parameters.AddWithValue("$num", number);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadChapter(r) : null;
    }

    public async Task<IReadOnlyList<Chapter>> ListChaptersAsync(string storyId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, story_id, number, title, status, opening_situation, summary, memory_selection_json, story_so_far_text, created_at, closed_at FROM chapters WHERE story_id = $sid ORDER BY number;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        var list = new List<Chapter>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadChapter(r));
        return list;
    }

    public async Task SaveTurnAsync(Turn t, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO turns (id, chapter_id, turn_number, player_text, narrator_text, suggestions_json, discarded_replies_json, is_discarded, created_at)
            VALUES ($id, $cid, $tnum, $ptxt, $ntxt, $sug, $disc, $isd, $created)
            ON CONFLICT(id) DO UPDATE SET
                player_text = excluded.player_text,
                narrator_text = excluded.narrator_text,
                suggestions_json = excluded.suggestions_json,
                discarded_replies_json = excluded.discarded_replies_json,
                is_discarded = excluded.is_discarded;
            """;
        cmd.Parameters.AddWithValue("$id", t.Id);
        cmd.Parameters.AddWithValue("$cid", t.ChapterId);
        cmd.Parameters.AddWithValue("$tnum", t.TurnNumber);
        cmd.Parameters.AddWithValue("$ptxt", t.PlayerText);
        cmd.Parameters.AddWithValue("$ntxt", t.NarratorText);
        cmd.Parameters.AddWithValue("$sug", JsonSerializer.Serialize(t.Suggestions, JsonOpts));
        cmd.Parameters.AddWithValue("$disc", JsonSerializer.Serialize(t.DiscardedReplies, JsonOpts));
        cmd.Parameters.AddWithValue("$isd", t.IsDiscarded ? 1 : 0);
        cmd.Parameters.AddWithValue("$created", t.CreatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<IReadOnlyList<Turn>> ListTurnsAsync(string chapterId, bool includeDiscarded = false, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = includeDiscarded
            ? "SELECT id, chapter_id, turn_number, player_text, narrator_text, suggestions_json, discarded_replies_json, is_discarded, created_at FROM turns WHERE chapter_id = $cid ORDER BY turn_number, created_at;"
            : "SELECT id, chapter_id, turn_number, player_text, narrator_text, suggestions_json, discarded_replies_json, is_discarded, created_at FROM turns WHERE chapter_id = $cid AND is_discarded = 0 ORDER BY turn_number;";
        cmd.Parameters.AddWithValue("$cid", chapterId);
        var list = new List<Turn>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            list.Add(new Turn
            {
                Id = r.GetString(0),
                ChapterId = r.GetString(1),
                TurnNumber = r.GetInt32(2),
                PlayerText = r.GetString(3),
                NarratorText = r.GetString(4),
                Suggestions = JsonSerializer.Deserialize<List<string>>(r.GetString(5), JsonOpts) ?? [],
                DiscardedReplies = JsonSerializer.Deserialize<List<string>>(r.GetString(6), JsonOpts) ?? [],
                IsDiscarded = r.GetInt32(7) != 0,
                CreatedAt = DateTimeOffset.Parse(r.GetString(8))
            });
        }
        return list;
    }

    public async Task SaveProposedChangesAsync(IEnumerable<ProposedChange> changes, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct);
        foreach (var ch in changes)
            await UpsertProposedChangeAsync(conn, tx, ch, ct);
        await tx.CommitAsync(ct);
    }

    private static async Task UpsertProposedChangeAsync(SqliteConnection conn, SqliteTransaction tx, ProposedChange ch, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            INSERT INTO proposed_changes (id, chapter_id, source_turn_number, change_type, payload_json, is_secret, affects_goal, validation_status, validation_message, review_status, applied_entity_id, previous_state_json, created_at, applied_at)
            VALUES ($id, $cid, $stnum, $type, $payload, $sec, $goal, $vstat, $vmsg, $rstat, $aeid, $prev, $created, $applied)
            ON CONFLICT(id) DO UPDATE SET
                payload_json = excluded.payload_json,
                validation_status = excluded.validation_status,
                validation_message = excluded.validation_message,
                review_status = excluded.review_status,
                applied_entity_id = excluded.applied_entity_id,
                previous_state_json = excluded.previous_state_json,
                applied_at = excluded.applied_at;
            """;
        cmd.Parameters.AddWithValue("$id", ch.Id);
        cmd.Parameters.AddWithValue("$cid", ch.ChapterId);
        cmd.Parameters.AddWithValue("$stnum", ch.SourceTurnNumber);
        cmd.Parameters.AddWithValue("$type", ch.ChangeType.ToString());
        cmd.Parameters.AddWithValue("$payload", ch.PayloadJson);
        cmd.Parameters.AddWithValue("$sec", ch.IsSecret ? 1 : 0);
        cmd.Parameters.AddWithValue("$goal", ch.AffectsGoal ? 1 : 0);
        cmd.Parameters.AddWithValue("$vstat", ch.ValidationStatus.ToString());
        cmd.Parameters.AddWithValue("$vmsg", (object?)ch.ValidationMessage ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$rstat", ch.ReviewStatus.ToString());
        cmd.Parameters.AddWithValue("$aeid", (object?)ch.AppliedEntityId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$prev", (object?)ch.PreviousStateJson ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$created", ch.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$applied", (object?)ch.AppliedAt?.ToString("O") ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<IReadOnlyList<ProposedChange>> ListProposedChangesAsync(string chapterId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, chapter_id, source_turn_number, change_type, payload_json, is_secret, affects_goal, validation_status, validation_message, review_status, applied_entity_id, previous_state_json, created_at, applied_at FROM proposed_changes WHERE chapter_id = $cid ORDER BY rowid;";
        cmd.Parameters.AddWithValue("$cid", chapterId);
        var list = new List<ProposedChange>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadProposedChange(r));
        return list;
    }

    private const string SelectImageColumns =
        "id, story_id, turn_id, file_path, visual_style, prompt, model, cast_member_ids_json, story_location_id, seed, workflow_name, reference_images_json, width, height, use_nsfw_lora, duration_ms, error_message, status, created_at";

    public async Task SaveImageAsync(StoryImage img, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO images (id, story_id, turn_id, file_path, visual_style, prompt, model, cast_member_ids_json, story_location_id, seed, workflow_name, reference_images_json, width, height, use_nsfw_lora, duration_ms, error_message, status, created_at)
            VALUES ($id, $sid, $tid, $path, $style, $prompt, $model, $cids, $slocId, $seed, $wf, $refs, $w, $h, $nsfw, $dur, $err, $status, $created)
            ON CONFLICT(id) DO UPDATE SET
                file_path = excluded.file_path,
                visual_style = excluded.visual_style,
                prompt = excluded.prompt,
                model = excluded.model,
                cast_member_ids_json = excluded.cast_member_ids_json,
                story_location_id = excluded.story_location_id,
                seed = excluded.seed,
                workflow_name = excluded.workflow_name,
                reference_images_json = excluded.reference_images_json,
                width = excluded.width,
                height = excluded.height,
                use_nsfw_lora = excluded.use_nsfw_lora,
                duration_ms = excluded.duration_ms,
                error_message = excluded.error_message,
                status = excluded.status;
            """;
        cmd.Parameters.AddWithValue("$id", img.Id);
        cmd.Parameters.AddWithValue("$sid", img.StoryId);
        cmd.Parameters.AddWithValue("$tid", img.TurnId);
        cmd.Parameters.AddWithValue("$path", img.FilePath);
        cmd.Parameters.AddWithValue("$style", img.VisualStyle);
        cmd.Parameters.AddWithValue("$prompt", img.Prompt);
        cmd.Parameters.AddWithValue("$model", img.Model);
        cmd.Parameters.AddWithValue("$cids", JsonSerializer.Serialize(img.CastMemberIds, JsonOpts));
        cmd.Parameters.AddWithValue("$slocId", (object?)img.StoryLocationId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$seed", (object?)img.Seed ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$wf", img.WorkflowName);
        cmd.Parameters.AddWithValue("$refs", JsonSerializer.Serialize(img.ReferenceImages, JsonOpts));
        cmd.Parameters.AddWithValue("$w", (object?)img.Width ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$h", (object?)img.Height ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$nsfw", img.UseNsfwLora ? 1 : 0);
        cmd.Parameters.AddWithValue("$dur", (object?)img.DurationMs ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$err", (object?)img.ErrorMessage ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$status", img.Status.ToString());
        cmd.Parameters.AddWithValue("$created", img.CreatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<StoryImage?> GetImageAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {SelectImageColumns} FROM images WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadStoryImage(r) : null;
    }

    public async Task<IReadOnlyList<StoryImage>> ListImagesAsync(string storyId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {SelectImageColumns} FROM images WHERE story_id = $sid ORDER BY created_at;";
        cmd.Parameters.AddWithValue("$sid", storyId);
        var list = new List<StoryImage>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadStoryImage(r));
        return list;
    }

    public async Task<IReadOnlyList<StoryImage>> ListImagesByTurnAsync(string turnId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {SelectImageColumns} FROM images WHERE turn_id = $tid ORDER BY created_at;";
        cmd.Parameters.AddWithValue("$tid", turnId);
        var list = new List<StoryImage>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadStoryImage(r));
        return list;
    }

    public async Task<IReadOnlyList<StoryImage>> ListImagesByChapterAsync(string chapterId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"""
            SELECT i.id, i.story_id, i.turn_id, i.file_path, i.visual_style, i.prompt, i.model, i.cast_member_ids_json, i.story_location_id, i.seed, i.workflow_name, i.reference_images_json, i.width, i.height, i.use_nsfw_lora, i.duration_ms, i.error_message, i.status, i.created_at
            FROM images i
            JOIN turns t ON t.id = i.turn_id
            WHERE t.chapter_id = $cid AND t.is_discarded = 0
            ORDER BY t.turn_number, i.created_at;
            """;
        cmd.Parameters.AddWithValue("$cid", chapterId);
        var list = new List<StoryImage>();
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct)) list.Add(ReadStoryImage(r));
        return list;
    }

    public async Task<bool> DeleteImageAsync(string id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM images WHERE id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    // ==========================================
    // Atomic Chapter Apply & Reopen (Undo)
    // ==========================================

    public async Task ApplyChapterChangesAsync(
        string storyId,
        string chapterId,
        string chapterSummary,
        IReadOnlyList<ProposedChange> acceptedChanges,
        IReadOnlyList<StoryConflict> newConflicts,
        CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct);

        int chapterNumber;
        await using (var getChap = conn.CreateCommand())
        {
            getChap.Transaction = tx;
            getChap.CommandText = "SELECT number FROM chapters WHERE id = $cid AND story_id = $sid;";
            getChap.Parameters.AddWithValue("$cid", chapterId);
            getChap.Parameters.AddWithValue("$sid", storyId);
            var scalar = await getChap.ExecuteScalarAsync(ct)
                ?? throw new InvalidOperationException($"Chapter '{chapterId}' not found for story '{storyId}'.");
            chapterNumber = Convert.ToInt32(scalar);
        }

        var now = DateTimeOffset.UtcNow;

        foreach (var change in acceptedChanges)
        {
            if (change.ReviewStatus is not (ReviewStatus.Accepted or ReviewStatus.Edited))
            {
                await UpsertProposedChangeAsync(conn, tx, change, ct);
                continue;
            }

            string? appliedEntityId = null;
            string? previousStateJson = null;

            switch (change.ChangeType)
            {
                case ProposedChangeType.AddFact:
                {
                    var p = JsonSerializer.Deserialize<AddFactPayload>(change.PayloadJson, JsonOpts)!;
                    var id = string.IsNullOrWhiteSpace(p.ExplicitId) ? $"f-{Guid.NewGuid():N}"[..12] : p.ExplicitId;
                    var fact = new Fact
                    {
                        Id = id,
                        StoryId = storyId,
                        Text = p.Text,
                        Category = p.Category,
                        Importance = p.Importance,
                        IsSecret = p.IsSecret,
                        Status = FactStatus.Active,
                        SourceChapterId = chapterId,
                        SourceChapterNumber = chapterNumber,
                        SourceTurnNumber = change.SourceTurnNumber,
                        Subjects = p.Subjects,
                        CreatedAt = now
                    };
                    await UpsertFactAsync(conn, tx, fact, ct);
                    appliedEntityId = id;
                    break;
                }

                case ProposedChangeType.ReplaceFact:
                {
                    var p = JsonSerializer.Deserialize<ReplaceFactPayload>(change.PayloadJson, JsonOpts)!;
                    var newId = string.IsNullOrWhiteSpace(p.ExplicitId) ? $"f-{Guid.NewGuid():N}"[..12] : p.ExplicitId;

                    string? prevStatus = null;
                    string? prevReplacedBy = null;
                    bool prevPinned = false;
                    await using (var q = conn.CreateCommand())
                    {
                        q.Transaction = tx;
                        q.CommandText = "SELECT status, replaced_by_fact_id, is_pinned FROM facts WHERE id = $oldId AND story_id = $sid;";
                        q.Parameters.AddWithValue("$oldId", p.TargetFactId);
                        q.Parameters.AddWithValue("$sid", storyId);
                        await using var r = await q.ExecuteReaderAsync(ct);
                        if (await r.ReadAsync(ct))
                        {
                            prevStatus = r.GetString(0);
                            prevReplacedBy = r.IsDBNull(1) ? null : r.GetString(1);
                            prevPinned = r.GetInt32(2) != 0;
                        }
                    }

                    var newFact = new Fact
                    {
                        Id = newId,
                        StoryId = storyId,
                        Text = p.NewText,
                        Category = p.Category,
                        Importance = p.Importance,
                        IsPinned = prevPinned,
                        IsSecret = p.IsSecret,
                        Status = FactStatus.Active,
                        SourceChapterId = chapterId,
                        SourceChapterNumber = chapterNumber,
                        SourceTurnNumber = change.SourceTurnNumber,
                        Subjects = p.Subjects,
                        CreatedAt = now
                    };
                    await UpsertFactAsync(conn, tx, newFact, ct);

                    await using (var upd = conn.CreateCommand())
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE facts SET status = 'Replaced', replaced_by_fact_id = $newId WHERE id = $oldId AND story_id = $sid;";
                        upd.Parameters.AddWithValue("$newId", newId);
                        upd.Parameters.AddWithValue("$oldId", p.TargetFactId);
                        upd.Parameters.AddWithValue("$sid", storyId);
                        await upd.ExecuteNonQueryAsync(ct);
                    }

                    appliedEntityId = newId;
                    previousStateJson = JsonSerializer.Serialize(new
                    {
                        replacedFactId = p.TargetFactId,
                        previousStatus = prevStatus ?? "Active",
                        previousReplacedBy = prevReplacedBy
                    }, JsonOpts);
                    break;
                }

                case ProposedChangeType.AddEvent:
                {
                    var p = JsonSerializer.Deserialize<AddEventPayload>(change.PayloadJson, JsonOpts)!;
                    var id = string.IsNullOrWhiteSpace(p.ExplicitId) ? $"e-{Guid.NewGuid():N}"[..12] : p.ExplicitId;
                    var ev = new StoryEvent
                    {
                        Id = id,
                        StoryId = storyId,
                        Text = p.Text,
                        Importance = p.Importance,
                        IsSecret = p.IsSecret,
                        SourceChapterId = chapterId,
                        SourceChapterNumber = chapterNumber,
                        SourceTurnNumber = change.SourceTurnNumber,
                        Subjects = p.Subjects,
                        CreatedAt = now
                    };
                    await UpsertEventAsync(conn, tx, ev, ct);
                    appliedEntityId = id;
                    break;
                }

                case ProposedChangeType.IntroduceCharacter:
                {
                    var p = JsonSerializer.Deserialize<IntroduceCharacterPayload>(change.PayloadJson, JsonOpts)!;
                    var id = string.IsNullOrWhiteSpace(p.ExplicitId) ? $"c-{Guid.NewGuid():N}"[..12] : p.ExplicitId;
                    var cm = new CastMember
                    {
                        Id = id,
                        StoryId = storyId,
                        Name = p.Name,
                        Role = CastRole.Npc,
                        Status = p.Status,
                        CurrentLocationId = p.CurrentLocationId,
                        ShortDescription = p.ShortDescription,
                        Personality = p.Personality,
                        WayOfSpeaking = p.WayOfSpeaking,
                        PhysicalAppearance = p.PhysicalAppearance,
                        CreatedAt = now,
                        UpdatedAt = now
                    };
                    await UpsertCastMemberAsync(conn, tx, cm, ct);
                    appliedEntityId = id;
                    break;
                }

                case ProposedChangeType.UpdateCastStatus:
                {
                    var p = JsonSerializer.Deserialize<UpdateCastStatusPayload>(change.PayloadJson, JsonOpts)!;
                    string? prevStatus = null;
                    string? prevLoc = null;
                    await using (var q = conn.CreateCommand())
                    {
                        q.Transaction = tx;
                        q.CommandText = "SELECT status, current_location_id FROM cast_members WHERE id = $id AND story_id = $sid;";
                        q.Parameters.AddWithValue("$id", p.CastMemberId);
                        q.Parameters.AddWithValue("$sid", storyId);
                        await using var r = await q.ExecuteReaderAsync(ct);
                        if (await r.ReadAsync(ct))
                        {
                            prevStatus = r.GetString(0);
                            prevLoc = r.IsDBNull(1) ? null : r.GetString(1);
                        }
                    }

                    await using (var upd = conn.CreateCommand())
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE cast_members SET status = $st, current_location_id = $loc, updated_at = $now WHERE id = $id AND story_id = $sid;";
                        upd.Parameters.AddWithValue("$st", p.Status.ToString());
                        upd.Parameters.AddWithValue("$loc", (object?)p.CurrentLocationId ?? DBNull.Value);
                        upd.Parameters.AddWithValue("$now", now.ToString("O"));
                        upd.Parameters.AddWithValue("$id", p.CastMemberId);
                        upd.Parameters.AddWithValue("$sid", storyId);
                        await upd.ExecuteNonQueryAsync(ct);
                    }

                    appliedEntityId = p.CastMemberId;
                    previousStateJson = JsonSerializer.Serialize(new { status = prevStatus, currentLocationId = prevLoc }, JsonOpts);
                    break;
                }

                case ProposedChangeType.MergeCharacters:
                {
                    var p = JsonSerializer.Deserialize<MergeCharactersPayload>(change.PayloadJson, JsonOpts)!;
                    string? prevStatus = null;
                    string? prevMerged = null;
                    await using (var q = conn.CreateCommand())
                    {
                        q.Transaction = tx;
                        q.CommandText = "SELECT status, merged_into_cast_member_id FROM cast_members WHERE id = $id AND story_id = $sid;";
                        q.Parameters.AddWithValue("$id", p.SourceCastMemberId);
                        q.Parameters.AddWithValue("$sid", storyId);
                        await using var r = await q.ExecuteReaderAsync(ct);
                        if (await r.ReadAsync(ct))
                        {
                            prevStatus = r.GetString(0);
                            prevMerged = r.IsDBNull(1) ? null : r.GetString(1);
                        }
                    }

                    var movedFactIds = new List<string>();
                    await using (var qf = conn.CreateCommand())
                    {
                        qf.Transaction = tx;
                        qf.CommandText = "SELECT fact_id FROM fact_subjects WHERE subject_kind = 'CastMember' AND subject_id = $src;";
                        qf.Parameters.AddWithValue("$src", p.SourceCastMemberId);
                        await using var r = await qf.ExecuteReaderAsync(ct);
                        while (await r.ReadAsync(ct)) movedFactIds.Add(r.GetString(0));
                    }

                    foreach (var fid in movedFactIds)
                    {
                        await using var ins = conn.CreateCommand();
                        ins.Transaction = tx;
                        ins.CommandText = "INSERT OR IGNORE INTO fact_subjects (fact_id, subject_kind, subject_id) VALUES ($fid, 'CastMember', $tgt);";
                        ins.Parameters.AddWithValue("$fid", fid);
                        ins.Parameters.AddWithValue("$tgt", p.TargetCastMemberId);
                        await ins.ExecuteNonQueryAsync(ct);
                    }
                    await using (var delf = conn.CreateCommand())
                    {
                        delf.Transaction = tx;
                        delf.CommandText = "DELETE FROM fact_subjects WHERE subject_kind = 'CastMember' AND subject_id = $src;";
                        delf.Parameters.AddWithValue("$src", p.SourceCastMemberId);
                        await delf.ExecuteNonQueryAsync(ct);
                    }

                    var movedEventIds = new List<string>();
                    await using (var qe = conn.CreateCommand())
                    {
                        qe.Transaction = tx;
                        qe.CommandText = "SELECT event_id FROM event_subjects WHERE subject_kind = 'CastMember' AND subject_id = $src;";
                        qe.Parameters.AddWithValue("$src", p.SourceCastMemberId);
                        await using var r = await qe.ExecuteReaderAsync(ct);
                        while (await r.ReadAsync(ct)) movedEventIds.Add(r.GetString(0));
                    }

                    foreach (var eid in movedEventIds)
                    {
                        await using var ins = conn.CreateCommand();
                        ins.Transaction = tx;
                        ins.CommandText = "INSERT OR IGNORE INTO event_subjects (event_id, subject_kind, subject_id) VALUES ($eid, 'CastMember', $tgt);";
                        ins.Parameters.AddWithValue("$eid", eid);
                        ins.Parameters.AddWithValue("$tgt", p.TargetCastMemberId);
                        await ins.ExecuteNonQueryAsync(ct);
                    }
                    await using (var dele = conn.CreateCommand())
                    {
                        dele.Transaction = tx;
                        dele.CommandText = "DELETE FROM event_subjects WHERE subject_kind = 'CastMember' AND subject_id = $src;";
                        dele.Parameters.AddWithValue("$src", p.SourceCastMemberId);
                        await dele.ExecuteNonQueryAsync(ct);
                    }

                    await using (var upd = conn.CreateCommand())
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE cast_members SET merged_into_cast_member_id = $tgt, status = 'Gone', updated_at = $now WHERE id = $src AND story_id = $sid;";
                        upd.Parameters.AddWithValue("$tgt", p.TargetCastMemberId);
                        upd.Parameters.AddWithValue("$now", now.ToString("O"));
                        upd.Parameters.AddWithValue("$src", p.SourceCastMemberId);
                        upd.Parameters.AddWithValue("$sid", storyId);
                        await upd.ExecuteNonQueryAsync(ct);
                    }

                    appliedEntityId = p.SourceCastMemberId;
                    previousStateJson = JsonSerializer.Serialize(new
                    {
                        sourceCastMemberId = p.SourceCastMemberId,
                        targetCastMemberId = p.TargetCastMemberId,
                        previousStatus = prevStatus,
                        previousMergedInto = prevMerged,
                        movedFactIds,
                        movedEventIds
                    }, JsonOpts);
                    break;
                }

                case ProposedChangeType.DiscoverLocation:
                {
                    var p = JsonSerializer.Deserialize<DiscoverLocationPayload>(change.PayloadJson, JsonOpts)!;
                    int prevDisc = 0;
                    await using (var q = conn.CreateCommand())
                    {
                        q.Transaction = tx;
                        q.CommandText = "SELECT discovered FROM story_locations WHERE id = $id AND story_id = $sid;";
                        q.Parameters.AddWithValue("$id", p.StoryLocationId);
                        q.Parameters.AddWithValue("$sid", storyId);
                        var sc = await q.ExecuteScalarAsync(ct);
                        if (sc is not null) prevDisc = Convert.ToInt32(sc);
                    }
                    await using (var upd = conn.CreateCommand())
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE story_locations SET discovered = 1, updated_at = $now WHERE id = $id AND story_id = $sid;";
                        upd.Parameters.AddWithValue("$now", now.ToString("O"));
                        upd.Parameters.AddWithValue("$id", p.StoryLocationId);
                        upd.Parameters.AddWithValue("$sid", storyId);
                        await upd.ExecuteNonQueryAsync(ct);
                    }
                    appliedEntityId = p.StoryLocationId;
                    previousStateJson = JsonSerializer.Serialize(new { discovered = prevDisc != 0 }, JsonOpts);
                    break;
                }

                case ProposedChangeType.IntroduceLocation:
                {
                    var p = JsonSerializer.Deserialize<IntroduceLocationPayload>(change.PayloadJson, JsonOpts)!;
                    var id = string.IsNullOrWhiteSpace(p.ExplicitId) ? $"loc-{Guid.NewGuid():N}"[..12] : p.ExplicitId;
                    var loc = new StoryLocation
                    {
                        Id = id,
                        StoryId = storyId,
                        Name = p.Name,
                        Description = p.Description,
                        Atmosphere = p.Atmosphere,
                        NotableElements = p.NotableElements,
                        Discovered = p.Discovered,
                        CreatedAt = now,
                        UpdatedAt = now
                    };
                    await UpsertStoryLocationAsync(conn, tx, loc, ct);
                    appliedEntityId = id;
                    break;
                }

                case ProposedChangeType.AddGoal:
                {
                    var p = JsonSerializer.Deserialize<AddGoalPayload>(change.PayloadJson, JsonOpts)!;
                    var id = string.IsNullOrWhiteSpace(p.ExplicitId) ? $"g-{Guid.NewGuid():N}"[..12] : p.ExplicitId;
                    var goal = new Goal
                    {
                        Id = id,
                        StoryId = storyId,
                        Level = p.Level,
                        ParentGoalId = p.ParentGoalId,
                        Text = p.Text,
                        Status = p.Status,
                        CreatedAt = now,
                        UpdatedAt = now
                    };
                    await UpsertGoalAsync(conn, tx, goal, ct);
                    appliedEntityId = id;
                    break;
                }

                case ProposedChangeType.UpdateGoal:
                {
                    var p = JsonSerializer.Deserialize<UpdateGoalPayload>(change.PayloadJson, JsonOpts)!;
                    Goal? prevGoal = null;
                    await using (var q = conn.CreateCommand())
                    {
                        q.Transaction = tx;
                        q.CommandText = "SELECT id, story_id, level, parent_goal_id, text, status, postpone_reason, resume_hint, postponed_at_chapter, achieved_event_id, replaced_by_goal_id, close_reason, edited_by_user, created_at, updated_at FROM goals WHERE id = $id AND story_id = $sid;";
                        q.Parameters.AddWithValue("$id", p.GoalId);
                        q.Parameters.AddWithValue("$sid", storyId);
                        await using var r = await q.ExecuteReaderAsync(ct);
                        if (await r.ReadAsync(ct)) prevGoal = ReadGoal(r);
                    }

                    if (prevGoal is not null)
                    {
                        var updated = prevGoal with
                        {
                            Status = p.NewStatus,
                            PostponeReason = p.NewStatus == GoalStatus.Postponed ? p.PostponeReason : prevGoal.PostponeReason,
                            ResumeHint = p.NewStatus == GoalStatus.Postponed ? p.ResumeHint : prevGoal.ResumeHint,
                            PostponedAtChapter = p.NewStatus == GoalStatus.Postponed ? chapterNumber : prevGoal.PostponedAtChapter,
                            AchievedEventId = p.AchievedEventId ?? prevGoal.AchievedEventId,
                            ReplacedByGoalId = p.ReplacedByGoalId ?? prevGoal.ReplacedByGoalId,
                            CloseReason = p.CloseReason ?? prevGoal.CloseReason,
                            UpdatedAt = now
                        };
                        await UpsertGoalAsync(conn, tx, updated, ct);
                        appliedEntityId = p.GoalId;
                        previousStateJson = JsonSerializer.Serialize(prevGoal, JsonOpts);
                    }
                    break;
                }
            }

            var appliedChange = change with
            {
                AppliedEntityId = appliedEntityId,
                PreviousStateJson = previousStateJson,
                AppliedAt = now
            };
            await UpsertProposedChangeAsync(conn, tx, appliedChange, ct);
        }

        foreach (var conflict in newConflicts)
            await InsertConflictAsync(conn, tx, conflict, ct);

        await using (var closeCmd = conn.CreateCommand())
        {
            closeCmd.Transaction = tx;
            closeCmd.CommandText = "UPDATE chapters SET status = 'Closed', summary = $sum, closed_at = $closed WHERE id = $cid AND story_id = $sid;";
            closeCmd.Parameters.AddWithValue("$sum", chapterSummary);
            closeCmd.Parameters.AddWithValue("$closed", now.ToString("O"));
            closeCmd.Parameters.AddWithValue("$cid", chapterId);
            closeCmd.Parameters.AddWithValue("$sid", storyId);
            await closeCmd.ExecuteNonQueryAsync(ct);
        }

        await tx.CommitAsync(ct);
    }

    public async Task ReopenLatestChapterAsync(string storyId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct);

        string? chapterId = null;
        await using (var q = conn.CreateCommand())
        {
            q.Transaction = tx;
            q.CommandText = "SELECT id FROM chapters WHERE story_id = $sid AND status = 'Closed' ORDER BY number DESC LIMIT 1;";
            q.Parameters.AddWithValue("$sid", storyId);
            chapterId = (await q.ExecuteScalarAsync(ct))?.ToString();
        }

        if (chapterId is null)
            throw new InvalidOperationException($"No closed chapter found for story '{storyId}'.");

        var changes = new List<ProposedChange>();
        await using (var qc = conn.CreateCommand())
        {
            qc.Transaction = tx;
            qc.CommandText = "SELECT id, chapter_id, source_turn_number, change_type, payload_json, is_secret, affects_goal, validation_status, validation_message, review_status, applied_entity_id, previous_state_json, created_at, applied_at FROM proposed_changes WHERE chapter_id = $cid AND applied_at IS NOT NULL ORDER BY rowid DESC;";
            qc.Parameters.AddWithValue("$cid", chapterId);
            await using var r = await qc.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct)) changes.Add(ReadProposedChange(r));
        }

        foreach (var ch in changes)
        {
            switch (ch.ChangeType)
            {
                case ProposedChangeType.AddFact when ch.AppliedEntityId is not null:
                    await ExecNonQueryAsync(conn, tx, "DELETE FROM facts WHERE id = $id;", ("$id", ch.AppliedEntityId), ct);
                    break;

                case ProposedChangeType.ReplaceFact when ch.AppliedEntityId is not null && ch.PreviousStateJson is not null:
                {
                    using var doc = JsonDocument.Parse(ch.PreviousStateJson);
                    var oldId = doc.RootElement.GetProperty("replacedFactId").GetString()!;
                    var prevStatus = doc.RootElement.GetProperty("previousStatus").GetString() ?? "Active";
                    var prevRepl = doc.RootElement.TryGetProperty("previousReplacedBy", out var pr) && pr.ValueKind == JsonValueKind.String ? pr.GetString() : null;

                    await using (var upd = conn.CreateCommand())
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE facts SET status = $st, replaced_by_fact_id = $repl WHERE id = $oldId;";
                        upd.Parameters.AddWithValue("$st", prevStatus);
                        upd.Parameters.AddWithValue("$repl", (object?)prevRepl ?? DBNull.Value);
                        upd.Parameters.AddWithValue("$oldId", oldId);
                        await upd.ExecuteNonQueryAsync(ct);
                    }
                    await ExecNonQueryAsync(conn, tx, "DELETE FROM facts WHERE id = $id;", ("$id", ch.AppliedEntityId), ct);
                    break;
                }

                case ProposedChangeType.AddEvent when ch.AppliedEntityId is not null:
                    await ExecNonQueryAsync(conn, tx, "DELETE FROM events WHERE id = $id;", ("$id", ch.AppliedEntityId), ct);
                    break;

                case ProposedChangeType.IntroduceCharacter when ch.AppliedEntityId is not null:
                    await ExecNonQueryAsync(conn, tx, "DELETE FROM cast_members WHERE id = $id;", ("$id", ch.AppliedEntityId), ct);
                    break;

                case ProposedChangeType.UpdateCastStatus when ch.AppliedEntityId is not null && ch.PreviousStateJson is not null:
                {
                    using var doc = JsonDocument.Parse(ch.PreviousStateJson);
                    var st = doc.RootElement.GetProperty("status").GetString()!;
                    var loc = doc.RootElement.TryGetProperty("currentLocationId", out var cl) && cl.ValueKind == JsonValueKind.String ? cl.GetString() : null;
                    await using var upd = conn.CreateCommand();
                    upd.Transaction = tx;
                    upd.CommandText = "UPDATE cast_members SET status = $st, current_location_id = $loc WHERE id = $id;";
                    upd.Parameters.AddWithValue("$st", st);
                    upd.Parameters.AddWithValue("$loc", (object?)loc ?? DBNull.Value);
                    upd.Parameters.AddWithValue("$id", ch.AppliedEntityId);
                    await upd.ExecuteNonQueryAsync(ct);
                    break;
                }

                case ProposedChangeType.MergeCharacters when ch.PreviousStateJson is not null:
                {
                    using var doc = JsonDocument.Parse(ch.PreviousStateJson);
                    var srcId = doc.RootElement.GetProperty("sourceCastMemberId").GetString()!;
                    var tgtId = doc.RootElement.GetProperty("targetCastMemberId").GetString()!;
                    var prevStatus = doc.RootElement.GetProperty("previousStatus").GetString() ?? "Present";
                    var prevMerged = doc.RootElement.TryGetProperty("previousMergedInto", out var pm) && pm.ValueKind == JsonValueKind.String ? pm.GetString() : null;

                    await using (var upd = conn.CreateCommand())
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE cast_members SET merged_into_cast_member_id = $m, status = $st WHERE id = $id;";
                        upd.Parameters.AddWithValue("$m", (object?)prevMerged ?? DBNull.Value);
                        upd.Parameters.AddWithValue("$st", prevStatus);
                        upd.Parameters.AddWithValue("$id", srcId);
                        await upd.ExecuteNonQueryAsync(ct);
                    }

                    foreach (var fidEl in doc.RootElement.GetProperty("movedFactIds").EnumerateArray())
                    {
                        var fid = fidEl.GetString()!;
                        await ExecNonQueryAsync(conn, tx, "DELETE FROM fact_subjects WHERE fact_id = $fid AND subject_kind = 'CastMember' AND subject_id = $tgt;", [("$fid", fid), ("$tgt", tgtId)], ct);
                        await ExecNonQueryAsync(conn, tx, "INSERT OR IGNORE INTO fact_subjects (fact_id, subject_kind, subject_id) VALUES ($fid, 'CastMember', $src);", [("$fid", fid), ("$src", srcId)], ct);
                    }
                    foreach (var eidEl in doc.RootElement.GetProperty("movedEventIds").EnumerateArray())
                    {
                        var eid = eidEl.GetString()!;
                        await ExecNonQueryAsync(conn, tx, "DELETE FROM event_subjects WHERE event_id = $eid AND subject_kind = 'CastMember' AND subject_id = $tgt;", [("$eid", eid), ("$tgt", tgtId)], ct);
                        await ExecNonQueryAsync(conn, tx, "INSERT OR IGNORE INTO event_subjects (event_id, subject_kind, subject_id) VALUES ($eid, 'CastMember', $src);", [("$eid", eid), ("$src", srcId)], ct);
                    }
                    break;
                }

                case ProposedChangeType.DiscoverLocation when ch.AppliedEntityId is not null && ch.PreviousStateJson is not null:
                {
                    using var doc = JsonDocument.Parse(ch.PreviousStateJson);
                    var prevDisc = doc.RootElement.GetProperty("discovered").GetBoolean();
                    await using var upd = conn.CreateCommand();
                    upd.Transaction = tx;
                    upd.CommandText = "UPDATE story_locations SET discovered = $d WHERE id = $id;";
                    upd.Parameters.AddWithValue("$d", prevDisc ? 1 : 0);
                    upd.Parameters.AddWithValue("$id", ch.AppliedEntityId);
                    await upd.ExecuteNonQueryAsync(ct);
                    break;
                }

                case ProposedChangeType.IntroduceLocation when ch.AppliedEntityId is not null:
                    await ExecNonQueryAsync(conn, tx, "DELETE FROM story_locations WHERE id = $id;", ("$id", ch.AppliedEntityId), ct);
                    break;

                case ProposedChangeType.AddGoal when ch.AppliedEntityId is not null:
                    await ExecNonQueryAsync(conn, tx, "DELETE FROM goals WHERE id = $id;", ("$id", ch.AppliedEntityId), ct);
                    break;

                case ProposedChangeType.UpdateGoal when ch.PreviousStateJson is not null:
                {
                    var prevGoal = JsonSerializer.Deserialize<Goal>(ch.PreviousStateJson, JsonOpts);
                    if (prevGoal is not null)
                        await UpsertGoalAsync(conn, tx, prevGoal, ct);
                    break;
                }
            }
        }

        await ExecNonQueryAsync(conn, tx, "DELETE FROM story_conflicts WHERE chapter_id = $cid;", ("$cid", chapterId), ct);
        await ExecNonQueryAsync(conn, tx, "UPDATE proposed_changes SET applied_at = NULL, applied_entity_id = NULL, previous_state_json = NULL, review_status = 'Pending' WHERE chapter_id = $cid;", ("$cid", chapterId), ct);
        await ExecNonQueryAsync(conn, tx, "UPDATE chapters SET status = 'Open', closed_at = NULL WHERE id = $cid;", ("$cid", chapterId), ct);

        await tx.CommitAsync(ct);
    }

    // ==========================================
    // Helpers & Readers
    // ==========================================

    private static async Task ExecNonQueryAsync(SqliteConnection conn, SqliteTransaction tx, string sql, (string Name, object Value) param, CancellationToken ct)
        => await ExecNonQueryAsync(conn, tx, sql, [param], ct);

    private static async Task ExecNonQueryAsync(SqliteConnection conn, SqliteTransaction tx, string sql, IEnumerable<(string Name, object Value)> parameters, CancellationToken ct)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var (name, val) in parameters)
            cmd.Parameters.AddWithValue(name, val);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<Dictionary<string, List<FactSubject>>> LoadFactSubjectsAsync(SqliteConnection conn, IReadOnlyList<string> factIds, CancellationToken ct)
    {
        var map = new Dictionary<string, List<FactSubject>>(StringComparer.Ordinal);
        if (factIds.Count == 0) return map;

        var paramNames = new List<string>(factIds.Count);
        await using var cmd = conn.CreateCommand();
        for (int i = 0; i < factIds.Count; i++)
        {
            var pname = $"$p{i}";
            paramNames.Add(pname);
            cmd.Parameters.AddWithValue(pname, factIds[i]);
        }
        cmd.CommandText = $"SELECT fact_id, subject_kind, subject_id FROM fact_subjects WHERE fact_id IN ({string.Join(",", paramNames)});";
        await using var r = await cmd.ExecuteReaderAsync(ct);
        while (await r.ReadAsync(ct))
        {
            var fid = r.GetString(0);
            var kind = Enum.Parse<SubjectKind>(r.GetString(1));
            var sid = r.GetString(2);
            if (!map.TryGetValue(fid, out var list))
            {
                list = [];
                map[fid] = list;
            }
            list.Add(new FactSubject(kind, sid));
        }
        return map;
    }

    internal static string SanitizeFtsQuery(string query)
    {
        var tokens = new List<string>();
        var current = new System.Text.StringBuilder();
        foreach (var ch in query)
        {
            if (char.IsLetterOrDigit(ch))
            {
                current.Append(ch);
            }
            else if (current.Length > 0)
            {
                if (current.Length >= 3)
                    tokens.Add($"\"{current}\"");
                current.Clear();
            }
        }
        if (current.Length >= 3)
            tokens.Add($"\"{current}\"");

        return tokens.Count == 0 ? string.Empty : string.Join(" OR ", tokens.Distinct(StringComparer.OrdinalIgnoreCase).Take(16));
    }

    public async Task<bool> ResetStoryAsync(string storyId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync(ct);

        bool exists;
        await using (var chk = conn.CreateCommand())
        {
            chk.Transaction = tx;
            chk.CommandText = "SELECT 1 FROM stories WHERE id = $sid;";
            chk.Parameters.AddWithValue("$sid", storyId);
            exists = await chk.ExecuteScalarAsync(ct) is not null;
        }

        if (!exists)
        {
            await tx.RollbackAsync(ct);
            return false;
        }

        var now = DateTimeOffset.UtcNow.ToString("O");

        var deleteStatements = new[]
        {
            "DELETE FROM story_conflicts WHERE story_id = $sid;",
            "DELETE FROM images WHERE story_id = $sid;",
            "DELETE FROM events WHERE story_id = $sid;",
            "DELETE FROM facts WHERE story_id = $sid;",
            "DELETE FROM chapters WHERE story_id = $sid;",
            "DELETE FROM cast_members WHERE story_id = $sid AND role != 'Protagonist' AND source_character_id IS NULL AND edited_by_user = 0;",
            "DELETE FROM story_locations WHERE story_id = $sid AND source_location_id IS NULL AND edited_by_user = 0;",
            "DELETE FROM goals WHERE story_id = $sid AND (level = 'Chapter' OR edited_by_user = 0);"
        };

        foreach (var sql in deleteStatements)
        {
            await using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("$sid", storyId);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        var resetStatements = new[]
        {
            """
            UPDATE cast_members
            SET status = CASE WHEN role = 'Protagonist' THEN 'Present' ELSE 'NotIntroduced' END,
                current_location_id = NULL,
                merged_into_cast_member_id = NULL,
                updated_at = $now
            WHERE story_id = $sid;
            """,
            """
            UPDATE story_locations
            SET discovered = CASE WHEN edited_by_user = 1 THEN discovered ELSE 0 END,
                updated_at = $now
            WHERE story_id = $sid;
            """,
            """
            UPDATE goals
            SET status = 'Active',
                postpone_reason = NULL,
                resume_hint = NULL,
                postponed_at_chapter = NULL,
                achieved_event_id = NULL,
                replaced_by_goal_id = NULL,
                close_reason = NULL,
                updated_at = $now
            WHERE story_id = $sid;
            """,
            "UPDATE stories SET updated_at = $now WHERE id = $sid;"
        };

        foreach (var sql in resetStatements)
        {
            await using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("$sid", storyId);
            cmd.Parameters.AddWithValue("$now", now);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        await tx.CommitAsync(ct);
        return true;
    }

    private static Character ReadCharacter(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        Name = r.GetString(1),
        IsProtagonist = r.GetInt32(2) != 0,
        ShortDescription = r.GetString(3),
        Personality = r.GetString(4),
        Preferences = r.GetString(5),
        WayOfSpeaking = r.GetString(6),
        PhysicalAppearance = r.GetString(7),
        Tags = JsonSerializer.Deserialize<List<string>>(r.GetString(8), JsonOpts) ?? [],
        CreatedAt = DateTimeOffset.Parse(r.GetString(9)),
        UpdatedAt = DateTimeOffset.Parse(r.GetString(10))
    };

    private static Portrait ReadPortrait(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        CharacterId = r.GetString(1),
        VisualStyle = r.GetString(2),
        FilePath = r.GetString(3),
        IsPrimary = r.GetInt32(4) != 0,
        CreatedAt = DateTimeOffset.Parse(r.GetString(5))
    };

    private static Location ReadLocation(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        Name = r.GetString(1),
        Description = r.GetString(2),
        Atmosphere = r.GetString(3),
        NotableElements = r.GetString(4),
        Tags = JsonSerializer.Deserialize<List<string>>(r.GetString(5), JsonOpts) ?? [],
        ReferenceImagePath = r.IsDBNull(6) ? null : r.GetString(6),
        CreatedAt = DateTimeOffset.Parse(r.GetString(7)),
        UpdatedAt = DateTimeOffset.Parse(r.GetString(8))
    };

    private static Story ReadStory(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        Title = r.GetString(1),
        Premise = r.GetString(2),
        Tone = r.GetString(3),
        Language = r.GetString(4),
        VisualStyle = r.GetString(5),
        NarratorRules = r.GetString(6),
        ContentLimits = r.GetString(7),
        ModelConfigJson = r.GetString(8),
        CreatedAt = DateTimeOffset.Parse(r.GetString(9)),
        UpdatedAt = DateTimeOffset.Parse(r.GetString(10))
    };

    private static CastMember ReadCastMember(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        StoryId = r.GetString(1),
        SourceCharacterId = r.IsDBNull(2) ? null : r.GetString(2),
        Name = r.GetString(3),
        Role = Enum.Parse<CastRole>(r.GetString(4)),
        Status = Enum.Parse<CastStatus>(r.GetString(5)),
        CurrentLocationId = r.IsDBNull(6) ? null : r.GetString(6),
        ShortDescription = r.GetString(7),
        Personality = r.GetString(8),
        Preferences = r.GetString(9),
        WayOfSpeaking = r.GetString(10),
        PhysicalAppearance = r.GetString(11),
        MergedIntoCastMemberId = r.IsDBNull(12) ? null : r.GetString(12),
        EditedByUser = r.GetInt32(13) != 0,
        CreatedAt = DateTimeOffset.Parse(r.GetString(14)),
        UpdatedAt = DateTimeOffset.Parse(r.GetString(15))
    };

    private static StoryLocation ReadStoryLocation(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        StoryId = r.GetString(1),
        SourceLocationId = r.IsDBNull(2) ? null : r.GetString(2),
        Name = r.GetString(3),
        Description = r.GetString(4),
        Atmosphere = r.GetString(5),
        NotableElements = r.GetString(6),
        ReferenceImagePath = r.IsDBNull(7) ? null : r.GetString(7),
        Discovered = r.GetInt32(8) != 0,
        EditedByUser = r.GetInt32(9) != 0,
        CreatedAt = DateTimeOffset.Parse(r.GetString(10)),
        UpdatedAt = DateTimeOffset.Parse(r.GetString(11))
    };

    private static StoryImage ReadStoryImage(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        StoryId = r.GetString(1),
        TurnId = r.GetString(2),
        FilePath = r.GetString(3),
        VisualStyle = r.GetString(4),
        Prompt = r.GetString(5),
        Model = r.GetString(6),
        CastMemberIds = JsonSerializer.Deserialize<List<string>>(r.GetString(7), JsonOpts) ?? [],
        StoryLocationId = r.IsDBNull(8) ? null : r.GetString(8),
        Seed = r.IsDBNull(9) ? null : r.GetInt64(9),
        WorkflowName = r.GetString(10),
        ReferenceImages = JsonSerializer.Deserialize<List<string>>(r.GetString(11), JsonOpts) ?? [],
        Width = r.IsDBNull(12) ? null : r.GetInt32(12),
        Height = r.IsDBNull(13) ? null : r.GetInt32(13),
        UseNsfwLora = r.GetInt32(14) != 0,
        DurationMs = r.IsDBNull(15) ? null : r.GetInt64(15),
        ErrorMessage = r.IsDBNull(16) ? null : r.GetString(16),
        Status = Enum.Parse<ImageStatus>(r.GetString(17)),
        CreatedAt = DateTimeOffset.Parse(r.GetString(18))
    };

    private static Goal ReadGoal(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        StoryId = r.GetString(1),
        Level = Enum.Parse<GoalLevel>(r.GetString(2)),
        ParentGoalId = r.IsDBNull(3) ? null : r.GetString(3),
        Text = r.GetString(4),
        Status = Enum.Parse<GoalStatus>(r.GetString(5)),
        PostponeReason = r.IsDBNull(6) ? null : r.GetString(6),
        ResumeHint = r.IsDBNull(7) ? null : r.GetString(7),
        PostponedAtChapter = r.IsDBNull(8) ? null : r.GetInt32(8),
        AchievedEventId = r.IsDBNull(9) ? null : r.GetString(9),
        ReplacedByGoalId = r.IsDBNull(10) ? null : r.GetString(10),
        CloseReason = r.IsDBNull(11) ? null : r.GetString(11),
        EditedByUser = r.GetInt32(12) != 0,
        CreatedAt = DateTimeOffset.Parse(r.GetString(13)),
        UpdatedAt = DateTimeOffset.Parse(r.GetString(14))
    };

    private static Fact ReadFact(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        StoryId = r.GetString(1),
        Text = r.GetString(2),
        Category = Enum.Parse<FactCategory>(r.GetString(3)),
        Importance = Enum.Parse<Importance>(r.GetString(4)),
        IsPinned = r.GetInt32(5) != 0,
        IsSecret = r.GetInt32(6) != 0,
        Status = Enum.Parse<FactStatus>(r.GetString(7)),
        ReplacedByFactId = r.IsDBNull(8) ? null : r.GetString(8),
        SourceChapterId = r.IsDBNull(9) ? null : r.GetString(9),
        SourceChapterNumber = r.GetInt32(10),
        SourceTurnNumber = r.GetInt32(11),
        EditedByUser = r.GetInt32(12) != 0,
        CreatedAt = DateTimeOffset.Parse(r.GetString(13))
    };

    private static Chapter ReadChapter(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        StoryId = r.GetString(1),
        Number = r.GetInt32(2),
        Title = r.GetString(3),
        Status = Enum.Parse<ChapterStatus>(r.GetString(4)),
        OpeningSituation = r.GetString(5),
        Summary = r.GetString(6),
        MemorySelectionJson = r.IsDBNull(7) ? null : r.GetString(7),
        StorySoFarText = r.IsDBNull(8) ? null : r.GetString(8),
        CreatedAt = DateTimeOffset.Parse(r.GetString(9)),
        ClosedAt = r.IsDBNull(10) ? null : DateTimeOffset.Parse(r.GetString(10))
    };

    private static ProposedChange ReadProposedChange(SqliteDataReader r) => new()
    {
        Id = r.GetString(0),
        ChapterId = r.GetString(1),
        SourceTurnNumber = r.GetInt32(2),
        ChangeType = Enum.Parse<ProposedChangeType>(r.GetString(3)),
        PayloadJson = r.GetString(4),
        IsSecret = r.GetInt32(5) != 0,
        AffectsGoal = r.GetInt32(6) != 0,
        ValidationStatus = Enum.Parse<ValidationStatus>(r.GetString(7)),
        ValidationMessage = r.IsDBNull(8) ? null : r.GetString(8),
        ReviewStatus = Enum.Parse<ReviewStatus>(r.GetString(9)),
        AppliedEntityId = r.IsDBNull(10) ? null : r.GetString(10),
        PreviousStateJson = r.IsDBNull(11) ? null : r.GetString(11),
        CreatedAt = DateTimeOffset.Parse(r.GetString(12)),
        AppliedAt = r.IsDBNull(13) ? null : DateTimeOffset.Parse(r.GetString(13))
    };
}

