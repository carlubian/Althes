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
  comfyUiReachable: boolean;
  comfyUiBaseUrl: string;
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
  referenceImagePath: string | null;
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
  referenceImagePath: string | null;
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

// ==========================================
// Phase 4: Interactive Play & Chapter Lifecycle
// ==========================================

export type ProposedChangeType =
  | 'AddFact'
  | 'ReplaceFact'
  | 'AddEvent'
  | 'IntroduceCharacter'
  | 'UpdateCastStatus'
  | 'MergeCharacters'
  | 'DiscoverLocation'
  | 'IntroduceLocation'
  | 'UpdateGoal'
  | 'AddGoal';

export type ReviewStatus = 'Pending' | 'Accepted' | 'Edited' | 'Rejected';

export interface ContextBudgetDto {
  estimatedUsedTokens: number;
  chapterTokenBudget: number;
  usageRatio: number;
  isWarning: boolean;
  isNearLimit: boolean;
}

export interface PlayTurnDto {
  id: string;
  turnNumber: number;
  playerText: string;
  narratorText: string;
  suggestions: string[];
  discardedReplyCount: number;
  createdAt: string;
}

export interface PlayChapterDetailDto {
  id: string;
  number: number;
  title: string;
  status: ChapterStatus;
  openingSituation: string;
  summary: string;
  turns: PlayTurnDto[];
  createdAt: string;
  closedAt: string | null;
}

export interface PlayStateDto {
  story: StoryDto;
  protagonist: CastMemberDto | null;
  activeChapter: PlayChapterDetailDto | null;
  chapters: SafeChapterSummaryDto[];
  budgetStatus: ContextBudgetDto | null;
  canReopenLatest: boolean;
  nextChapterNumber: number;
  llmReachable: boolean;
  comfyUiReachable: boolean;
  currentWorkload: string;
  hasPendingReviewDraft: boolean;
}

export interface TurnMetricsDto {
  promptTokens: number;
  cachedPromptTokens: number;
  completionTokens: number;
  cacheHitPercent: number;
  timeToFirstTokenMs: number;
  completionTokensPerSecond: number;
  durationMs: number;
}

export interface TurnActionResponse {
  turn: PlayTurnDto;
  budgetStatus: ContextBudgetDto;
}

export interface RewindTurnsResponse {
  discardedCount: number;
  turns: PlayTurnDto[];
  budgetStatus: ContextBudgetDto;
}

export interface ReviewVisibleChangeDto {
  id: string;
  sourceTurnNumber: number;
  changeType: ProposedChangeType;
  typeLabel: string;
  displayText: string;
  secondaryText: string | null;
  supportsTextEdit: boolean;
  supportsSecretToggle: boolean;
  isSecret: boolean;
  category: string | null;
  importance: string | null;
}

export interface ReviewVisibleConflictDto {
  id: string;
  existingFactId: string;
  existingFactText: string;
  proposedText: string;
  conflictReason: string;
}

export interface ChapterCloseReviewDto {
  chapterId: string;
  chapterNumber: number;
  chapterTitle: string;
  closingNarrationText: string | null;
  chapterSummary: string;
  visibleChanges: ReviewVisibleChangeDto[];
  visibleConflicts: ReviewVisibleConflictDto[];
  hiddenChangeCount: number;
  hiddenConflictCount: number;
}

export interface ReviewChangeDecisionRequest {
  changeId: string;
  decision: ReviewStatus;
  editedText?: string;
  isSecret?: boolean;
}

export interface ReviewConflictDecisionRequest {
  conflictId: string;
  resolution: ConflictResolutionStatus;
  replacementText?: string;
  isSecret?: boolean;
}

export interface CommitCloseChapterResponse {
  closedChapter: SafeChapterSummaryDto;
  nextChapterNumber: number;
  storySoFarPreview: string;
  hiddenChangeCount: number;
  hiddenConflictCount: number;
}

// ==========================================
// Milestone 2: Scene Images
// ==========================================

export type ImageStatus = 'Pending' | 'Generating' | 'Ready' | 'Failed' | 'Cancelled';

export type ImageSwapPhase =
  | 'SavingKvCache'
  | 'BuildingVisualPrompt'
  | 'UnloadingTextModel'
  | 'GeneratingImage'
  | 'RestoringTextModel'
  | 'Completed';

export interface GenerateTurnImageRequest {
  aspectRatio?: 'landscape' | 'square';
  seed?: number;
  steps?: number;
}

export interface ImagePhaseEvent {
  phase: ImageSwapPhase | string;
  message: string;
}

export interface ImagePromptReferenceDto {
  role: string;
  entityId: string;
  entityName: string;
  relativePath: string;
  megapixels: number;
}

export interface ImagePromptEvent {
  imageId: string;
  englishPrompt: string;
  selectedCastMemberIds: string[];
  selectedLocationId: string | null;
  useNsfwLora: boolean;
  width: number;
  height: number;
  reasoning: string;
  references: ImagePromptReferenceDto[];
}

export interface ImageProgressEvent {
  stage: string;
  currentStep: number | null;
  totalSteps: number | null;
  message: string | null;
}

export interface StoryImageDto {
  id: string;
  storyId: string;
  turnId: string;
  filePath: string;
  visualStyle: string;
  prompt: string;
  model: string;
  castMemberIds: string[];
  storyLocationId: string | null;
  seed: number | null;
  workflowName: string;
  referenceImages: string[];
  width: number | null;
  height: number | null;
  useNsfwLora: boolean;
  durationMs: number | null;
  errorMessage: string | null;
  status: ImageStatus;
  createdAt: string;
}
