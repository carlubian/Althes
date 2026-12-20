namespace Althes.Memory;

public static class ExtractionSchemas
{
    public const string ChapterExtractionJsonSchema = """
    {
      "type": "object",
      "additionalProperties": false,
      "required": ["chapterSummary", "events", "factChanges", "castUpdates", "locationUpdates", "goalUpdates"],
      "properties": {
        "chapterSummary": {
          "type": "string",
          "description": "Brief objective summary of what happened in the chapter (no unrevealed narrator secrets)."
        },
        "events": {
          "type": "array",
          "items": {
            "type": "object",
            "additionalProperties": false,
            "required": ["text", "importance", "isSecret", "subjectIds", "sourceTurn"],
            "properties": {
              "text": { "type": "string" },
              "importance": { "type": "string", "enum": ["low", "medium", "high"] },
              "isSecret": { "type": "boolean" },
              "subjectIds": { "type": "array", "items": { "type": "string" } },
              "sourceTurn": { "type": "integer", "minimum": 1 }
            }
          }
        },
        "factChanges": {
          "type": "array",
          "items": {
            "type": "object",
            "additionalProperties": false,
            "required": ["action", "targetFactId", "text", "category", "importance", "isSecret", "subjectIds", "sourceTurn"],
            "properties": {
              "action": { "type": "string", "enum": ["add_fact", "replace_fact"] },
              "targetFactId": { "type": ["string", "null"] },
              "text": { "type": "string" },
              "category": { "type": "string", "enum": ["trait", "relationship", "possession", "secret", "world_rule", "claim", "state"] },
              "importance": { "type": "string", "enum": ["low", "medium", "high"] },
              "isSecret": { "type": "boolean" },
              "subjectIds": { "type": "array", "items": { "type": "string" } },
              "sourceTurn": { "type": "integer", "minimum": 1 }
            }
          }
        },
        "castUpdates": {
          "type": "array",
          "items": {
            "type": "object",
            "additionalProperties": false,
            "required": ["action", "castMemberId", "targetCastMemberId", "name", "shortDescription", "status", "currentLocationId", "reason", "sourceTurn"],
            "properties": {
              "action": { "type": "string", "enum": ["introduce_character", "update_cast_status", "merge_characters"] },
              "castMemberId": { "type": ["string", "null"] },
              "targetCastMemberId": { "type": ["string", "null"] },
              "name": { "type": ["string", "null"] },
              "shortDescription": { "type": ["string", "null"] },
              "status": { "type": "string", "enum": ["not_introduced", "present", "absent", "gone"] },
              "currentLocationId": { "type": ["string", "null"] },
              "reason": { "type": ["string", "null"] },
              "sourceTurn": { "type": "integer", "minimum": 1 }
            }
          }
        },
        "locationUpdates": {
          "type": "array",
          "items": {
            "type": "object",
            "additionalProperties": false,
            "required": ["action", "locationId", "name", "description", "sourceTurn"],
            "properties": {
              "action": { "type": "string", "enum": ["discover_location", "introduce_location"] },
              "locationId": { "type": ["string", "null"] },
              "name": { "type": ["string", "null"] },
              "description": { "type": ["string", "null"] },
              "sourceTurn": { "type": "integer", "minimum": 1 }
            }
          }
        },
        "goalUpdates": {
          "type": "array",
          "items": {
            "type": "object",
            "additionalProperties": false,
            "required": ["action", "goalId", "level", "parentGoalId", "text", "status", "postponeReason", "resumeHint", "closeReason", "sourceTurn"],
            "properties": {
              "action": { "type": "string", "enum": ["add_goal", "update_goal"] },
              "goalId": { "type": ["string", "null"] },
              "level": { "type": "string", "enum": ["story", "chapter"] },
              "parentGoalId": { "type": ["string", "null"] },
              "text": { "type": ["string", "null"] },
              "status": { "type": "string", "enum": ["pending", "active", "postponed", "achieved", "replaced"] },
              "postponeReason": { "type": ["string", "null"] },
              "resumeHint": { "type": ["string", "null"] },
              "closeReason": { "type": ["string", "null"] },
              "sourceTurn": { "type": "integer", "minimum": 1 }
            }
          }
        }
      }
    }
    """;

    public const string ContradictionCheckJsonSchema = """
    {
      "type": "object",
      "additionalProperties": false,
      "required": ["conflicts"],
      "properties": {
        "conflicts": {
          "type": "array",
          "items": {
            "type": "object",
            "additionalProperties": false,
            "required": ["proposedChangeId", "existingFactId", "reason", "isDirectContradiction"],
            "properties": {
              "proposedChangeId": { "type": "string" },
              "existingFactId": { "type": "string" },
              "reason": { "type": "string" },
              "isDirectContradiction": { "type": "boolean" }
            }
          }
        }
      }
    }
    """;
}
