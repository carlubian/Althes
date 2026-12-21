import type {
  CastMemberDto,
  CastRole,
  CastStatus,
  ChapterCloseReviewDto,
  CharacterDto,
  CharacterUpsertRequest,
  CommitCloseChapterResponse,
  ConflictResolutionStatus,
  ContextBudgetDto,
  FactCategory,
  FactDto,
  FactStatus,
  GenerateStoryGoalsResponse,
  GenerateTurnImageRequest,
  GoalDto,
  GoalLevel,
  GoalStatus,
  ImagePhaseEvent,
  ImageProgressEvent,
  ImagePromptEvent,
  Importance,
  LocationDto,
  LocationUpsertRequest,
  PlayChapterDetailDto,
  PlayStateDto,
  PlayTurnDto,
  Portrait,
  ReviewChangeDecisionRequest,
  ReviewConflictDecisionRequest,
  RewindTurnsResponse,
  StoryConflictDto,
  StoryDto,
  StoryImageDto,
  StoryLocationDto,
  StoryManageDto,
  StoryOverviewDto,
  StorySummaryDto,
  SystemHealth,
  TurnActionResponse,
  TurnMetricsDto,
} from './types';

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const resp = await fetch(`/api/v1${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(init?.headers ?? {}),
    },
    ...init,
  });

  if (!resp.ok) {
    let message = `Error HTTP ${resp.status}`;
    try {
      const body = await resp.json();
      if (body?.error) message = body.error;
    } catch {
      // ignore non-json error body
    }
    throw new Error(message);
  }

  if (resp.status === 204) {
    return undefined as T;
  }

  return (await resp.json()) as T;
}

async function uploadMultipart<T>(path: string, formData: FormData): Promise<T> {
  const resp = await fetch(`/api/v1${path}`, {
    method: 'POST',
    body: formData,
  });

  if (!resp.ok) {
    let message = `Error HTTP ${resp.status}`;
    try {
      const body = await resp.json();
      if (body?.error) message = body.error;
    } catch {
      // ignore non-json error body
    }
    throw new Error(message);
  }

  return (await resp.json()) as T;
}

export function getImageUrl(relativePath: string | null | undefined): string | null {
  if (!relativePath) return null;
  const cleaned = relativePath.replace(/\\/g, '/').replace(/^\/+/, '');
  const withoutPrefix = cleaned.replace(/^images\//i, '');
  if (!withoutPrefix) return null;
  return `/api/v1/images/${withoutPrefix}`;
}

export interface SseHandlers {
  onEvent: (event: string, data: unknown) => void;
  signal?: AbortSignal;
}

async function postSse(path: string, body: unknown, { onEvent, signal }: SseHandlers): Promise<void> {
  const resp = await fetch(`/api/v1${path}`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'text/event-stream',
    },
    body: JSON.stringify(body),
    signal,
  });

  if (!resp.ok) {
    let message = `Error HTTP ${resp.status}`;
    try {
      const errBody = await resp.json();
      if (errBody?.error) message = errBody.error;
    } catch {
      // ignore
    }
    throw new Error(message);
  }

  const reader = resp.body?.getReader();
  if (!reader) return;

  const decoder = new TextDecoder();
  let buffer = '';

  const dispatchBlock = (block: string) => {
    const lines = block.split(/\r?\n/);
    let eventName = 'message';
    const dataLines: string[] = [];
    for (const line of lines) {
      if (line.startsWith('event:')) {
        eventName = line.slice(6).trim();
      } else if (line.startsWith('data:')) {
        dataLines.push(line.slice(5).trimStart());
      }
    }
    if (dataLines.length === 0) return;
    const raw = dataLines.join('\n');
    let parsed: unknown = raw;
    try {
      parsed = JSON.parse(raw);
    } catch {
      // keep raw string
    }
    onEvent(eventName, parsed);
  };

  while (true) {
    const { done, value } = await reader.read();
    if (done) break;
    buffer += decoder.decode(value, { stream: true });
    let sepIdx: number;
    while ((sepIdx = buffer.search(/\r?\n\r?\n/)) !== -1) {
      const block = buffer.slice(0, sepIdx);
      const match = buffer.slice(sepIdx).match(/^\r?\n\r?\n/);
      buffer = buffer.slice(sepIdx + (match ? match[0].length : 2));
      if (block.trim().length > 0) {
        dispatchBlock(block);
      }
    }
  }

  if (buffer.trim().length > 0) {
    dispatchBlock(buffer);
  }
}

export const api = {
  // System
  getHealth: () => request<SystemHealth>('/health'),

  // Library — Characters & Portraits (M2)
  listCharacters: (params?: { protagonist?: boolean; q?: string }) => {
    const qs = new URLSearchParams();
    if (params?.protagonist !== undefined) qs.set('protagonist', String(params.protagonist));
    if (params?.q) qs.set('q', params.q);
    const suffix = qs.toString() ? `?${qs.toString()}` : '';
    return request<CharacterDto[]>(`/characters${suffix}`);
  },
  createCharacter: (body: CharacterUpsertRequest) =>
    request<CharacterDto>('/characters', { method: 'POST', body: JSON.stringify(body) }),
  updateCharacter: (id: string, body: CharacterUpsertRequest) =>
    request<CharacterDto>(`/characters/${id}`, { method: 'PUT', body: JSON.stringify(body) }),
  deleteCharacter: (id: string) =>
    request<void>(`/characters/${id}`, { method: 'DELETE' }),
  addPortraitSlot: (characterId: string, body: { visualStyle: string; isPrimary: boolean }) =>
    request<Portrait>(`/characters/${characterId}/portraits`, { method: 'POST', body: JSON.stringify(body) }),
  uploadPortrait: (
    characterId: string,
    file: File,
    options?: { visualStyle?: string; isPrimary?: boolean },
  ) => {
    const fd = new FormData();
    fd.append('file', file);
    if (options?.visualStyle) fd.append('visualStyle', options.visualStyle);
    if (options?.isPrimary !== undefined) fd.append('isPrimary', String(options.isPrimary));
    return uploadMultipart<Portrait>(`/characters/${characterId}/portraits/upload`, fd);
  },
  setPrimaryPortrait: (characterId: string, portraitId: string) =>
    request<Portrait>(`/characters/${characterId}/portraits/${portraitId}/primary`, { method: 'PUT' }),
  deletePortraitSlot: (characterId: string, portraitId: string) =>
    request<void>(`/characters/${characterId}/portraits/${portraitId}`, { method: 'DELETE' }),

  // Library — Locations
  listLocations: (q?: string) => {
    const suffix = q ? `?q=${encodeURIComponent(q)}` : '';
    return request<LocationDto[]>(`/locations${suffix}`);
  },
  createLocation: (body: LocationUpsertRequest) =>
    request<LocationDto>('/locations', { method: 'POST', body: JSON.stringify(body) }),
  updateLocation: (id: string, body: LocationUpsertRequest) =>
    request<LocationDto>(`/locations/${id}`, { method: 'PUT', body: JSON.stringify(body) }),
  deleteLocation: (id: string) =>
    request<void>(`/locations/${id}`, { method: 'DELETE' }),
  uploadLocationImage: (locationId: string, file: File) => {
    const fd = new FormData();
    fd.append('file', file);
    return uploadMultipart<LocationDto>(`/locations/${locationId}/image`, fd);
  },
  deleteLocationImage: (locationId: string) =>
    request<LocationDto>(`/locations/${locationId}/image`, { method: 'DELETE' }),

  // Stories (Safe)
  listStories: (q?: string) => {
    const suffix = q ? `?q=${encodeURIComponent(q)}` : '';
    return request<StorySummaryDto[]>(`/stories${suffix}`);
  },
  getStoryOverview: (id: string) => request<StoryOverviewDto>(`/stories/${id}`),
  createStory: (body: {
    title: string;
    premise: string;
    tone: string;
    language: string;
    visualStyle: string;
    narratorRules: string;
    contentLimits: string;
    protagonistCharacterId: string;
    npcCharacterIds: string[];
    locationIds: string[];
    discoveredLocationIds?: string[];
    initialGoals: { text: string; status: GoalStatus }[];
  }) => request<StoryDto>('/stories', { method: 'POST', body: JSON.stringify(body) }),
  updateStory: (
    id: string,
    body: {
      title: string;
      premise: string;
      tone: string;
      language: string;
      visualStyle: string;
      narratorRules: string;
      contentLimits: string;
      modelConfigJson?: string;
    },
  ) => request<StoryDto>(`/stories/${id}`, { method: 'PUT', body: JSON.stringify(body) }),
  deleteStory: (id: string) => request<void>(`/stories/${id}`, { method: 'DELETE' }),
  resetStory: (id: string) => request<StoryDto>(`/stories/${id}/reset`, { method: 'POST' }),
  duplicateStory: (
    id: string,
    body?: {
      title?: string;
      premise?: string;
      tone?: string;
      language?: string;
      visualStyle?: string;
      narratorRules?: string;
      contentLimits?: string;
      discoveredStoryLocationIds?: string[];
      copyGoals?: boolean;
    },
  ) => request<StoryDto>(`/stories/${id}/duplicate`, { method: 'POST', body: JSON.stringify(body ?? {}) }),
  generateDraftGoals: (body: {
    title: string;
    premise: string;
    tone: string;
    language: string;
    narratorRules: string;
    protagonistCharacterId?: string;
    npcCharacterIds: string[];
    locationIds: string[];
    count?: number;
  }) =>
    request<GenerateStoryGoalsResponse>('/stories/generate-goals', {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  // Manage Story (Full author inspector)
  getStoryManage: (id: string) => request<StoryManageDto>(`/stories/${id}/manage`),

  addCastMember: (
    storyId: string,
    body: {
      sourceCharacterId?: string;
      name?: string;
      role: CastRole;
      status: CastStatus;
      currentLocationId?: string | null;
      shortDescription?: string;
      personality?: string;
      preferences?: string;
      wayOfSpeaking?: string;
      physicalAppearance?: string;
    },
  ) => request<CastMemberDto>(`/stories/${storyId}/cast`, { method: 'POST', body: JSON.stringify(body) }),

  updateCastMember: (
    storyId: string,
    castId: string,
    body: {
      name: string;
      status: CastStatus;
      currentLocationId?: string | null;
      shortDescription: string;
      personality: string;
      preferences: string;
      wayOfSpeaking: string;
      physicalAppearance: string;
    },
  ) => request<CastMemberDto>(`/stories/${storyId}/cast/${castId}`, { method: 'PUT', body: JSON.stringify(body) }),

  deleteCastMember: (storyId: string, castId: string) =>
    request<void>(`/stories/${storyId}/cast/${castId}`, { method: 'DELETE' }),

  promoteCastToLibrary: (storyId: string, castId: string) =>
    request<CharacterDto>(`/stories/${storyId}/cast/${castId}/promote-to-library`, { method: 'POST' }),

  addStoryLocation: (
    storyId: string,
    body: {
      sourceLocationId?: string;
      name?: string;
      description?: string;
      atmosphere?: string;
      notableElements?: string;
      discovered: boolean;
    },
  ) => request<StoryLocationDto>(`/stories/${storyId}/locations`, { method: 'POST', body: JSON.stringify(body) }),

  updateStoryLocation: (
    storyId: string,
    locId: string,
    body: {
      name: string;
      description: string;
      atmosphere: string;
      notableElements: string;
      discovered: boolean;
    },
  ) => request<StoryLocationDto>(`/stories/${storyId}/locations/${locId}`, { method: 'PUT', body: JSON.stringify(body) }),

  deleteStoryLocation: (storyId: string, locId: string) =>
    request<void>(`/stories/${storyId}/locations/${locId}`, { method: 'DELETE' }),

  uploadStoryLocationImage: (storyId: string, locId: string, file: File) => {
    const fd = new FormData();
    fd.append('file', file);
    return uploadMultipart<StoryLocationDto>(`/stories/${storyId}/locations/${locId}/image`, fd);
  },

  deleteStoryLocationImage: (storyId: string, locId: string) =>
    request<StoryLocationDto>(`/stories/${storyId}/locations/${locId}/image`, { method: 'DELETE' }),

  promoteLocationToLibrary: (storyId: string, locId: string) =>
    request<LocationDto>(`/stories/${storyId}/locations/${locId}/promote-to-library`, { method: 'POST' }),

  createGoal: (
    storyId: string,
    body: { level: GoalLevel; parentGoalId?: string | null; text: string; status: GoalStatus },
  ) => request<GoalDto>(`/stories/${storyId}/goals`, { method: 'POST', body: JSON.stringify(body) }),

  updateGoal: (
    storyId: string,
    goalId: string,
    body: {
      text: string;
      level: GoalLevel;
      parentGoalId?: string | null;
      status: GoalStatus;
      postponeReason?: string | null;
      resumeHint?: string | null;
      closeReason?: string | null;
    },
  ) => request<GoalDto>(`/stories/${storyId}/goals/${goalId}`, { method: 'PUT', body: JSON.stringify(body) }),

  generateStoryGoals: (storyId: string, count = 3) =>
    request<GenerateStoryGoalsResponse>(`/stories/${storyId}/goals/generate?count=${count}`, { method: 'POST' }),

  createFact: (
    storyId: string,
    body: { text: string; category: FactCategory; importance: Importance; isPinned: boolean; isSecret: boolean },
  ) => request<FactDto>(`/stories/${storyId}/facts`, { method: 'POST', body: JSON.stringify(body) }),

  updateFact: (
    storyId: string,
    factId: string,
    body: {
      text: string;
      category: FactCategory;
      importance: Importance;
      isPinned: boolean;
      isSecret: boolean;
      status: FactStatus;
    },
  ) => request<FactDto>(`/stories/${storyId}/facts/${factId}`, { method: 'PUT', body: JSON.stringify(body) }),

  resolveConflict: (
    storyId: string,
    conflictId: string,
    body: { resolution: ConflictResolutionStatus; replacementText?: string; isSecret?: boolean },
  ) =>
    request<StoryConflictDto>(`/stories/${storyId}/conflicts/${conflictId}/resolve`, {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  // ==========================================
  // Phase 4: Interactive Play & Chapter Lifecycle
  // ==========================================
  getPlayState: (storyId: string) => request<PlayStateDto>(`/stories/${storyId}/play`),

  getChapterTranscript: (storyId: string, chapterId: string) =>
    request<PlayChapterDetailDto>(`/stories/${storyId}/play/chapters/${chapterId}`),

  openChapterStream: (
    storyId: string,
    body: { title?: string; openingSituation?: string; generateOpeningScene: boolean },
    handlers: {
      onToken?: (delta: string) => void;
      onState?: (state: PlayStateDto) => void;
      onError?: (message: string) => void;
      signal?: AbortSignal;
    },
  ) =>
    postSse(`/stories/${storyId}/play/chapters/open`, body, {
      signal: handlers.signal,
      onEvent: (event, data) => {
        if (event === 'token') handlers.onToken?.((data as { delta: string }).delta);
        else if (event === 'state') handlers.onState?.(data as PlayStateDto);
        else if (event === 'error') handlers.onError?.((data as { error: string }).error);
      },
    }),

  submitTurnStream: (
    storyId: string,
    playerText: string,
    handlers: {
      onToken?: (delta: string) => void;
      onTurn?: (payload: { turn: PlayTurnDto; budgetStatus: ContextBudgetDto; metrics: TurnMetricsDto }) => void;
      onSuggestions?: (payload: { turnId: string; suggestions: string[] }) => void;
      onError?: (message: string) => void;
      signal?: AbortSignal;
    },
  ) =>
    postSse(`/stories/${storyId}/play/turns/stream`, { playerText }, {
      signal: handlers.signal,
      onEvent: (event, data) => {
        if (event === 'token') handlers.onToken?.((data as { delta: string }).delta);
        else if (event === 'turn')
          handlers.onTurn?.(data as { turn: PlayTurnDto; budgetStatus: ContextBudgetDto; metrics: TurnMetricsDto });
        else if (event === 'suggestions')
          handlers.onSuggestions?.(data as { turnId: string; suggestions: string[] });
        else if (event === 'error') handlers.onError?.((data as { error: string }).error);
      },
    }),

  editLastTurn: (storyId: string, narratorText: string) =>
    request<TurnActionResponse>(`/stories/${storyId}/play/turns/last`, {
      method: 'PUT',
      body: JSON.stringify({ narratorText }),
    }),

  regenerateLastTurnStream: (
    storyId: string,
    handlers: {
      onToken?: (delta: string) => void;
      onTurn?: (payload: { turn: PlayTurnDto; budgetStatus: ContextBudgetDto; metrics: TurnMetricsDto }) => void;
      onSuggestions?: (payload: { turnId: string; suggestions: string[] }) => void;
      onError?: (message: string) => void;
      signal?: AbortSignal;
    },
  ) =>
    postSse(`/stories/${storyId}/play/turns/last/regenerate`, {}, {
      signal: handlers.signal,
      onEvent: (event, data) => {
        if (event === 'token') handlers.onToken?.((data as { delta: string }).delta);
        else if (event === 'turn')
          handlers.onTurn?.(data as { turn: PlayTurnDto; budgetStatus: ContextBudgetDto; metrics: TurnMetricsDto });
        else if (event === 'suggestions')
          handlers.onSuggestions?.(data as { turnId: string; suggestions: string[] });
        else if (event === 'error') handlers.onError?.((data as { error: string }).error);
      },
    }),

  rewindToTurn: (storyId: string, targetTurnNumber: number) =>
    request<RewindTurnsResponse>(`/stories/${storyId}/play/turns/rewind`, {
      method: 'POST',
      body: JSON.stringify({ targetTurnNumber }),
    }),

  prepareCloseChapterStream: (
    storyId: string,
    body: { generateClosingScene: boolean; runSemanticContradictionCheck: boolean },
    handlers: {
      onStatus?: (message: string) => void;
      onToken?: (delta: string) => void;
      onReview?: (review: ChapterCloseReviewDto) => void;
      onError?: (message: string) => void;
      signal?: AbortSignal;
    },
  ) =>
    postSse(`/stories/${storyId}/play/chapters/close/prepare`, body, {
      signal: handlers.signal,
      onEvent: (event, data) => {
        if (event === 'status') handlers.onStatus?.((data as { message: string }).message);
        else if (event === 'token') handlers.onToken?.((data as { delta: string }).delta);
        else if (event === 'review') handlers.onReview?.(data as ChapterCloseReviewDto);
        else if (event === 'error') handlers.onError?.((data as { error: string }).error);
      },
    }),

  getPendingCloseReview: (storyId: string) =>
    request<ChapterCloseReviewDto>(`/stories/${storyId}/play/chapters/close/review`),

  commitCloseChapter: (
    storyId: string,
    body: {
      chapterSummary?: string;
      changeDecisions: ReviewChangeDecisionRequest[];
      conflictDecisions: ReviewConflictDecisionRequest[];
    },
  ) =>
    request<CommitCloseChapterResponse>(`/stories/${storyId}/play/chapters/close/commit`, {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  reopenLatestChapter: (storyId: string) =>
    request<PlayStateDto>(`/stories/${storyId}/play/chapters/reopen`, { method: 'POST' }),

  // ==========================================
  // Milestone 2: Scene Images
  // ==========================================
  listChapterImages: (storyId: string, chapterId: string) =>
    request<StoryImageDto[]>(`/stories/${storyId}/chapters/${chapterId}/images`),

  listTurnImages: (storyId: string, chapterId: string, turnId: string) =>
    request<StoryImageDto[]>(`/stories/${storyId}/chapters/${chapterId}/turns/${turnId}/images`),

  generateTurnImageStream: (
    storyId: string,
    chapterId: string,
    turnId: string,
    body: GenerateTurnImageRequest,
    handlers: {
      onPhase?: (event: ImagePhaseEvent) => void;
      onPrompt?: (event: ImagePromptEvent) => void;
      onProgress?: (event: ImageProgressEvent) => void;
      onImage?: (image: StoryImageDto) => void;
      onDone?: (image: StoryImageDto) => void;
      onCancelled?: (payload: { imageId?: string; message?: string }) => void;
      onError?: (message: string) => void;
      signal?: AbortSignal;
    },
  ) =>
    postSse(`/stories/${storyId}/chapters/${chapterId}/turns/${turnId}/images`, body, {
      signal: handlers.signal,
      onEvent: (event, data) => {
        if (event === 'phase') handlers.onPhase?.(data as ImagePhaseEvent);
        else if (event === 'prompt') handlers.onPrompt?.(data as ImagePromptEvent);
        else if (event === 'progress') handlers.onProgress?.(data as ImageProgressEvent);
        else if (event === 'image') handlers.onImage?.(data as StoryImageDto);
        else if (event === 'done') handlers.onDone?.((data as { image: StoryImageDto }).image);
        else if (event === 'cancelled') handlers.onCancelled?.(data as { imageId?: string; message?: string });
        else if (event === 'error') handlers.onError?.((data as { error: string }).error);
      },
    }),

  cancelTurnImage: (storyId: string, chapterId: string, turnId: string) =>
    request<{ cancelled: boolean; turnId: string }>(
      `/stories/${storyId}/chapters/${chapterId}/turns/${turnId}/images/cancel`,
      { method: 'POST' },
    ),

  deleteTurnImage: (storyId: string, chapterId: string, turnId: string, imageId: string) =>
    request<void>(`/stories/${storyId}/chapters/${chapterId}/turns/${turnId}/images/${imageId}`, {
      method: 'DELETE',
    }),
};
