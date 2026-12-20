export type CastRole = 'Protagonist' | 'Npc';
export type CastStatus = 'NotIntroduced' | 'Present' | 'Absent' | 'Gone';
export type GoalLevel = 'Story' | 'Chapter';
export type GoalStatus = 'Pending' | 'Active' | 'Postponed' | 'Achieved' | 'Replaced';
export type FactCategory = 'Trait' | 'Relationship' | 'Possession' | 'Secret' | 'WorldRule' | 'Claim' | 'State';
export type Importance = 'Low' | 'Medium' | 'High';
export type FactStatus = 'Active' | 'Replaced' | 'Retracted';
export type ChapterStatus = 'Open' | 'Closed';
export type ConflictResolutionStatus = 'Open' | 'KeepExisting' | 'AcceptProposed' | 'Dismissed';
export type SubjectKind = 'CastMember' | 'StoryLocation' | 'Goal' | 'Keyword';

export interface SystemHealth {
  status: string;
  databaseStatus: string;
  llmReachable: boolean;
  llmProvider: string;
  llmBaseUrl: string;
  defaultModel: string;
  currentWorkload: string;
  characterCount: number;
  protagonistCount: number;
  locationCount: number;
  storyCount: number;
}

export interface Portrait {
  id: string;
  characterId: string;
  visualStyle: string;
  filePath: string;
  isPrimary: boolean;
  createdAt: string;
}

export interface CharacterDto {
  id: string;
  name: string;
  isProtagonist: boolean;
  shortDescription: string;
  personality: string;
  preferences: string;
  wayOfSpeaking: string;
  physicalAppearance: string;
  tags: string[];
  portraits: Portrait[];
  createdAt: string;
  updatedAt: string;
}

export interface CharacterUpsertRequest {
  name: string;
  isProtagonist: boolean;
  shortDescription: string;
  personality: string;
  preferences: string;
  wayOfSpeaking: string;
  physicalAppearance: string;
  tags: string[];
}

export interface LocationDto {
  id: string;
  name: string;
  description: string;
  atmosphere: string;
  notableElements: string;
  tags: string[];
  createdAt: string;
  updatedAt: string;
}

export interface LocationUpsertRequest {
  name: string;
  description: string;
  atmosphere: string;
  notableElements: string;
  tags: string[];
}

export interface StoryDto {
  id: string;
  title: string;
  premise: string;
  tone: string;
  language: string;
  visualStyle: string;
  narratorRules: string;
  contentLimits: string;
  modelConfigJson: string;
  createdAt: string;
  updatedAt: string;
}

export interface StorySummaryDto {
  id: string;
  title: string;
  premise: string;
  tone: string;
  language: string;
  visualStyle: string;
  protagonistName: string | null;
  castCount: number;
  locationCount: number;
  chapterCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface CastMemberDto {
  id: string;
  storyId: string;
  sourceCharacterId: string | null;
  name: string;
  role: CastRole;
  status: CastStatus;
  currentLocationId: string | null;
  shortDescription: string;
  personality: string;
  preferences: string;
  wayOfSpeaking: string;
  physicalAppearance: string;
  mergedIntoCastMemberId: string | null;
  editedByUser: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface StoryLocationDto {
  id: string;
  storyId: string;
  sourceLocationId: string | null;
  name: string;
  description: string;
  atmosphere: string;
  notableElements: string;
  discovered: boolean;
  editedByUser: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface SafeChapterSummaryDto {
  id: string;
  number: number;
  title: string;
  status: ChapterStatus;
  openingSituation: string;
  summary: string;
  createdAt: string;
  closedAt: string | null;
}

export interface StoryOverviewDto {
  story: StoryDto;
  protagonist: CastMemberDto | null;
  knownCast: CastMemberDto[];
  discoveredLocations: StoryLocationDto[];
  chapters: SafeChapterSummaryDto[];
  publicFactCount: number;
  publicEventCount: number;
}

export interface GoalDto {
  id: string;
  storyId: string;
  level: GoalLevel;
  parentGoalId: string | null;
  text: string;
  status: GoalStatus;
  postponeReason: string | null;
  resumeHint: string | null;
  postponedAtChapter: number | null;
  achievedEventId: string | null;
  replacedByGoalId: string | null;
  closeReason: string | null;
  editedByUser: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface FactSubject {
  kind: SubjectKind;
  subjectId: string;
}

export interface FactDto {
  id: string;
  storyId: string;
  text: string;
  category: FactCategory;
  importance: Importance;
  isPinned: boolean;
  isSecret: boolean;
  status: FactStatus;
  replacedByFactId: string | null;
  sourceChapterId: string | null;
  sourceChapterNumber: number;
  sourceTurnNumber: number;
  editedByUser: boolean;
  subjects: FactSubject[];
  createdAt: string;
}

export interface StoryEventDto {
  id: string;
  storyId: string;
  text: string;
  importance: Importance;
  isSecret: boolean;
  sourceChapterId: string | null;
  sourceChapterNumber: number;
  sourceTurnNumber: number;
  subjects: FactSubject[];
  createdAt: string;
}

export interface StoryConflictDto {
  id: string;
  storyId: string;
  chapterId: string;
  proposedChangeId: string;
  existingFactId: string;
  proposedText: string;
  conflictReason: string;
  isHidden: boolean;
  resolutionStatus: ConflictResolutionStatus;
  createdAt: string;
  resolvedAt: string | null;
}

export interface ConflictDetailDto {
  conflict: StoryConflictDto;
  existingFactText: string;
  existingFactIsSecret: boolean;
}

export interface StoryManageDto {
  story: StoryDto;
  cast: CastMemberDto[];
  locations: StoryLocationDto[];
  goals: GoalDto[];
  facts: FactDto[];
  events: StoryEventDto[];
  conflicts: ConflictDetailDto[];
  chapters: SafeChapterSummaryDto[];
}

export interface GeneratedGoalDto {
  text: string;
  rationale: string;
}

export interface GenerateStoryGoalsResponse {
  goals: GeneratedGoalDto[];
  model: string;
}
