import type {
  CastMemberDto,
  CastRole,
  CastStatus,
  CharacterDto,
  CharacterUpsertRequest,
  ConflictResolutionStatus,
  FactCategory,
  FactDto,
  FactStatus,
  GenerateStoryGoalsResponse,
  GoalDto,
  GoalLevel,
  GoalStatus,
  Importance,
  LocationDto,
  LocationUpsertRequest,
  Portrait,
  StoryConflictDto,
  StoryDto,
  StoryLocationDto,
  StoryManageDto,
  StoryOverviewDto,
  StorySummaryDto,
  SystemHealth,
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
};
