-- Migration 002: M2 local image support (location references + scene image generation metadata)

ALTER TABLE locations ADD COLUMN reference_image_path TEXT NULL;
ALTER TABLE story_locations ADD COLUMN reference_image_path TEXT NULL;

ALTER TABLE images ADD COLUMN story_location_id TEXT NULL REFERENCES story_locations(id) ON DELETE SET NULL;
ALTER TABLE images ADD COLUMN seed INTEGER NULL;
ALTER TABLE images ADD COLUMN workflow_name TEXT NOT NULL DEFAULT '';
ALTER TABLE images ADD COLUMN reference_images_json TEXT NOT NULL DEFAULT '[]';
ALTER TABLE images ADD COLUMN width INTEGER NULL;
ALTER TABLE images ADD COLUMN height INTEGER NULL;
ALTER TABLE images ADD COLUMN use_nsfw_lora INTEGER NOT NULL DEFAULT 0;
ALTER TABLE images ADD COLUMN duration_ms INTEGER NULL;
ALTER TABLE images ADD COLUMN error_message TEXT NULL;

CREATE INDEX IF NOT EXISTS ix_images_turn ON images(turn_id);
