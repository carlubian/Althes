-- Migration 001: Initial Althes M1 schema + inactive M2 image hooks

CREATE TABLE IF NOT EXISTS schema_migrations (
    version TEXT PRIMARY KEY,
    applied_at TEXT NOT NULL
);

-- ==========================================
-- Library (reusable across stories)
-- ==========================================

CREATE TABLE IF NOT EXISTS characters (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    is_protagonist INTEGER NOT NULL DEFAULT 0,
    short_description TEXT NOT NULL DEFAULT '',
    personality TEXT NOT NULL DEFAULT '',
    preferences TEXT NOT NULL DEFAULT '',
    way_of_speaking TEXT NOT NULL DEFAULT '',
    physical_appearance TEXT NOT NULL DEFAULT '',
    tags_json TEXT NOT NULL DEFAULT '[]',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);

-- M2 inactive hook: portrait per character and visual style
CREATE TABLE IF NOT EXISTS portraits (
    id TEXT PRIMARY KEY,
    character_id TEXT NOT NULL REFERENCES characters(id) ON DELETE CASCADE,
    visual_style TEXT NOT NULL,
    file_path TEXT NOT NULL,
    is_primary INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_portraits_character ON portraits(character_id);

CREATE TABLE IF NOT EXISTS locations (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    atmosphere TEXT NOT NULL DEFAULT '',
    notable_elements TEXT NOT NULL DEFAULT '',
    tags_json TEXT NOT NULL DEFAULT '[]',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);

-- ==========================================
-- Story definition and isolated state
-- ==========================================

CREATE TABLE IF NOT EXISTS stories (
    id TEXT PRIMARY KEY,
    title TEXT NOT NULL,
    premise TEXT NOT NULL DEFAULT '',
    tone TEXT NOT NULL DEFAULT '',
    language TEXT NOT NULL DEFAULT 'es',
    visual_style TEXT NOT NULL DEFAULT '',
    narrator_rules TEXT NOT NULL DEFAULT '',
    content_limits TEXT NOT NULL DEFAULT '',
    model_config_json TEXT NOT NULL DEFAULT '{}',
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS story_locations (
    id TEXT PRIMARY KEY,
    story_id TEXT NOT NULL REFERENCES stories(id) ON DELETE CASCADE,
    source_location_id TEXT NULL REFERENCES locations(id) ON DELETE SET NULL,
    name TEXT NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    atmosphere TEXT NOT NULL DEFAULT '',
    notable_elements TEXT NOT NULL DEFAULT '',
    discovered INTEGER NOT NULL DEFAULT 0,
    edited_by_user INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_story_locations_story ON story_locations(story_id);

CREATE TABLE IF NOT EXISTS cast_members (
    id TEXT PRIMARY KEY,
    story_id TEXT NOT NULL REFERENCES stories(id) ON DELETE CASCADE,
    source_character_id TEXT NULL REFERENCES characters(id) ON DELETE SET NULL,
    name TEXT NOT NULL,
    role TEXT NOT NULL,
    status TEXT NOT NULL,
    current_location_id TEXT NULL REFERENCES story_locations(id) ON DELETE SET NULL,
    short_description TEXT NOT NULL DEFAULT '',
    personality TEXT NOT NULL DEFAULT '',
    preferences TEXT NOT NULL DEFAULT '',
    way_of_speaking TEXT NOT NULL DEFAULT '',
    physical_appearance TEXT NOT NULL DEFAULT '',
    merged_into_cast_member_id TEXT NULL REFERENCES cast_members(id) ON DELETE SET NULL,
    edited_by_user INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_cast_members_story ON cast_members(story_id);

CREATE TABLE IF NOT EXISTS chapters (
    id TEXT PRIMARY KEY,
    story_id TEXT NOT NULL REFERENCES stories(id) ON DELETE CASCADE,
    number INTEGER NOT NULL,
    title TEXT NOT NULL DEFAULT '',
    status TEXT NOT NULL,
    opening_situation TEXT NOT NULL DEFAULT '',
    summary TEXT NOT NULL DEFAULT '',
    memory_selection_json TEXT NULL,
    story_so_far_text TEXT NULL,
    created_at TEXT NOT NULL,
    closed_at TEXT NULL,
    UNIQUE(story_id, number)
);
CREATE INDEX IF NOT EXISTS ix_chapters_story_number ON chapters(story_id, number);

CREATE TABLE IF NOT EXISTS turns (
    id TEXT PRIMARY KEY,
    chapter_id TEXT NOT NULL REFERENCES chapters(id) ON DELETE CASCADE,
    turn_number INTEGER NOT NULL,
    player_text TEXT NOT NULL,
    narrator_text TEXT NOT NULL,
    suggestions_json TEXT NOT NULL DEFAULT '[]',
    discarded_replies_json TEXT NOT NULL DEFAULT '[]',
    is_discarded INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_turns_chapter_number ON turns(chapter_id, turn_number);

CREATE TABLE IF NOT EXISTS events (
    id TEXT PRIMARY KEY,
    story_id TEXT NOT NULL REFERENCES stories(id) ON DELETE CASCADE,
    text TEXT NOT NULL,
    importance TEXT NOT NULL,
    is_secret INTEGER NOT NULL DEFAULT 0,
    source_chapter_id TEXT NULL REFERENCES chapters(id) ON DELETE SET NULL,
    source_chapter_number INTEGER NOT NULL DEFAULT 0,
    source_turn_number INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_events_story ON events(story_id, source_chapter_number);

CREATE TABLE IF NOT EXISTS event_subjects (
    event_id TEXT NOT NULL REFERENCES events(id) ON DELETE CASCADE,
    subject_kind TEXT NOT NULL,
    subject_id TEXT NOT NULL,
    PRIMARY KEY (event_id, subject_kind, subject_id)
);

CREATE TABLE IF NOT EXISTS goals (
    id TEXT PRIMARY KEY,
    story_id TEXT NOT NULL REFERENCES stories(id) ON DELETE CASCADE,
    level TEXT NOT NULL,
    parent_goal_id TEXT NULL REFERENCES goals(id) ON DELETE SET NULL,
    text TEXT NOT NULL,
    status TEXT NOT NULL,
    postpone_reason TEXT NULL,
    resume_hint TEXT NULL,
    postponed_at_chapter INTEGER NULL,
    achieved_event_id TEXT NULL REFERENCES events(id) ON DELETE SET NULL,
    replaced_by_goal_id TEXT NULL REFERENCES goals(id) ON DELETE SET NULL,
    close_reason TEXT NULL,
    edited_by_user INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_goals_story ON goals(story_id, status);

CREATE TABLE IF NOT EXISTS facts (
    id TEXT PRIMARY KEY,
    story_id TEXT NOT NULL REFERENCES stories(id) ON DELETE CASCADE,
    text TEXT NOT NULL,
    category TEXT NOT NULL,
    importance TEXT NOT NULL,
    is_pinned INTEGER NOT NULL DEFAULT 0,
    is_secret INTEGER NOT NULL DEFAULT 0,
    status TEXT NOT NULL,
    replaced_by_fact_id TEXT NULL REFERENCES facts(id) ON DELETE SET NULL,
    source_chapter_id TEXT NULL REFERENCES chapters(id) ON DELETE SET NULL,
    source_chapter_number INTEGER NOT NULL DEFAULT 0,
    source_turn_number INTEGER NOT NULL DEFAULT 0,
    edited_by_user INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_facts_story_status ON facts(story_id, status);

CREATE TABLE IF NOT EXISTS fact_subjects (
    fact_id TEXT NOT NULL REFERENCES facts(id) ON DELETE CASCADE,
    subject_kind TEXT NOT NULL,
    subject_id TEXT NOT NULL,
    PRIMARY KEY (fact_id, subject_kind, subject_id)
);
CREATE INDEX IF NOT EXISTS ix_fact_subjects_lookup ON fact_subjects(subject_kind, subject_id);

-- FTS5 full-text search index over facts
CREATE VIRTUAL TABLE IF NOT EXISTS facts_fts USING fts5(
    fact_id UNINDEXED,
    story_id UNINDEXED,
    text
);

CREATE TRIGGER IF NOT EXISTS trg_facts_ai AFTER INSERT ON facts BEGIN
    INSERT INTO facts_fts(fact_id, story_id, text) VALUES (new.id, new.story_id, new.text);
END;

CREATE TRIGGER IF NOT EXISTS trg_facts_ad AFTER DELETE ON facts BEGIN
    DELETE FROM facts_fts WHERE fact_id = old.id;
END;

CREATE TRIGGER IF NOT EXISTS trg_facts_au AFTER UPDATE OF text ON facts BEGIN
    DELETE FROM facts_fts WHERE fact_id = old.id;
    INSERT INTO facts_fts(fact_id, story_id, text) VALUES (new.id, new.story_id, new.text);
END;

CREATE TABLE IF NOT EXISTS proposed_changes (
    id TEXT PRIMARY KEY,
    chapter_id TEXT NOT NULL REFERENCES chapters(id) ON DELETE CASCADE,
    source_turn_number INTEGER NOT NULL,
    change_type TEXT NOT NULL,
    payload_json TEXT NOT NULL,
    is_secret INTEGER NOT NULL DEFAULT 0,
    affects_goal INTEGER NOT NULL DEFAULT 0,
    validation_status TEXT NOT NULL,
    validation_message TEXT NULL,
    review_status TEXT NOT NULL,
    applied_entity_id TEXT NULL,
    previous_state_json TEXT NULL,
    created_at TEXT NOT NULL,
    applied_at TEXT NULL
);
CREATE INDEX IF NOT EXISTS ix_proposed_changes_chapter ON proposed_changes(chapter_id);

CREATE TABLE IF NOT EXISTS story_conflicts (
    id TEXT PRIMARY KEY,
    story_id TEXT NOT NULL REFERENCES stories(id) ON DELETE CASCADE,
    chapter_id TEXT NOT NULL REFERENCES chapters(id) ON DELETE CASCADE,
    proposed_change_id TEXT NOT NULL REFERENCES proposed_changes(id) ON DELETE CASCADE,
    existing_fact_id TEXT NOT NULL REFERENCES facts(id) ON DELETE CASCADE,
    proposed_text TEXT NOT NULL,
    conflict_reason TEXT NOT NULL DEFAULT '',
    is_hidden INTEGER NOT NULL DEFAULT 0,
    resolution_status TEXT NOT NULL,
    created_at TEXT NOT NULL,
    resolved_at TEXT NULL
);
CREATE INDEX IF NOT EXISTS ix_story_conflicts_story ON story_conflicts(story_id, resolution_status);

-- M2 inactive hook: per-turn generated scene images
CREATE TABLE IF NOT EXISTS images (
    id TEXT PRIMARY KEY,
    story_id TEXT NOT NULL REFERENCES stories(id) ON DELETE CASCADE,
    turn_id TEXT NOT NULL REFERENCES turns(id) ON DELETE CASCADE,
    file_path TEXT NOT NULL,
    visual_style TEXT NOT NULL DEFAULT '',
    prompt TEXT NOT NULL DEFAULT '',
    model TEXT NOT NULL DEFAULT '',
    cast_member_ids_json TEXT NOT NULL DEFAULT '[]',
    status TEXT NOT NULL,
    created_at TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_images_story ON images(story_id);
