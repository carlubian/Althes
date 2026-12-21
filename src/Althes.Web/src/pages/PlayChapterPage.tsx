import { useEffect, useMemo, useRef, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import {
  AlertTriangle,
  ArrowLeft,
  BookOpen,
  Check,
  Edit3,
  History,
  ImagePlus,
  Loader2,
  Play,
  RefreshCw,
  RotateCcw,
  Send,
  ShieldAlert,
  Sparkles,
  Square,
  Undo2,
  X,
} from 'lucide-react';
import { api } from '../api/client';
import type {
  CommitCloseChapterResponse,
  PlayChapterDetailDto,
  PlayStateDto,
  PlayTurnDto,
  StoryImageDto,
  TurnMetricsDto,
} from '../api/types';
import { ChapterCloseReviewModal } from '../components/ChapterCloseReviewModal';
import {
  SceneImageLightbox,
  TurnImageProgressCard,
  TurnSceneGallery,
  type ActiveImageGenState,
} from '../components/TurnSceneImages';
import { Badge, Dialog, EmptyState, getInitials, useToast } from '../components/ui';

function formatTokens(n: number): string {
  if (n >= 1000) return `${(n / 1000).toFixed(1)}K`;
  return String(n);
}

function renderParagraphs(text: string) {
  const parts = text
    .split(/\n{2,}/)
    .map((p) => p.trim())
    .filter(Boolean);
  if (parts.length === 0) return <p>{text}</p>;
  return parts.map((p, idx) => (
    <p key={idx} style={{ whiteSpace: 'pre-wrap' }}>
      {p}
    </p>
  ));
}

export function PlayChapterPage() {
  const { storyId } = useParams();
  const { notify } = useToast();

  const [state, setState] = useState<PlayStateDto | null>(null);
  const [loading, setLoading] = useState(true);

  // Viewing a past closed chapter read-only (null means viewing active chapter or open-chapter prompt)
  const [viewingChapterId, setViewingChapterId] = useState<string | null>(null);
  const [archivedChapter, setArchivedChapter] = useState<PlayChapterDetailDto | null>(null);
  const [loadingArchive, setLoadingArchive] = useState(false);

  // Open new chapter form
  const [newChapterTitle, setNewChapterTitle] = useState('');
  const [newOpeningSituation, setNewOpeningSituation] = useState('');
  const [generateOpening, setGenerateOpening] = useState(true);
  const [openingStreamText, setOpeningStreamText] = useState('');
  const [isOpeningChapter, setIsOpeningChapter] = useState(false);

  // Active play composer & streaming
  const [playerInput, setPlayerInput] = useState('');
  const [isStreaming, setIsStreaming] = useState(false);
  const [pendingPlayerText, setPendingPlayerText] = useState<string | null>(null);
  const [streamingNarratorText, setStreamingNarratorText] = useState('');
  const [isRegenerating, setIsRegenerating] = useState(false);
  const [waitingSuggestions, setWaitingSuggestions] = useState(false);
  const [lastMetrics, setLastMetrics] = useState<TurnMetricsDto | null>(null);

  // Edit last turn inline
  const [editingLastTurn, setEditingLastTurn] = useState(false);
  const [editDraft, setEditDraft] = useState('');
  const [savingEdit, setSavingEdit] = useState(false);

  // Dialogs
  const [rewindTarget, setRewindTarget] = useState<PlayTurnDto | null>(null);
  const [rewinding, setRewinding] = useState(false);
  const [reopenConfirmOpen, setReopenConfirmOpen] = useState(false);
  const [reopening, setReopening] = useState(false);
  const [closeModalOpen, setCloseModalOpen] = useState(false);
  const [lastCloseInfo, setLastCloseInfo] = useState<CommitCloseChapterResponse | null>(null);

  // Milestone 2: Scene image generation, gallery, and lightbox
  const [imagesByTurnId, setImagesByTurnId] = useState<Record<string, StoryImageDto[]>>({});
  const [activeImageGen, setActiveImageGen] = useState<ActiveImageGenState | null>(null);
  const [deletingImageId, setDeletingImageId] = useState<string | null>(null);
  const [lightboxItem, setLightboxItem] = useState<{ image: StoryImageDto; turnLabel: string } | null>(null);

  const abortRef = useRef<AbortController | null>(null);
  const imageAbortRef = useRef<AbortController | null>(null);
  const bottomRef = useRef<HTMLDivElement | null>(null);
  const composerRef = useRef<HTMLTextAreaElement | null>(null);

  const loadPlayState = async () => {
    if (!storyId) return;
    setLoading(true);
    try {
      const data = await api.getPlayState(storyId);
      setState(data);
      setGenerateOpening(data.llmReachable);
      setNewChapterTitle(`Capítulo ${data.nextChapterNumber}`);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo cargar la sesión de juego.', 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    setViewingChapterId(null);
    setArchivedChapter(null);
    setLastCloseInfo(null);
    setImagesByTurnId({});
    setActiveImageGen(null);
    setLightboxItem(null);
    void loadPlayState();
    return () => {
      abortRef.current?.abort();
      imageAbortRef.current?.abort();
    };
  }, [storyId]);

  useEffect(() => {
    if (!storyId || !viewingChapterId) {
      setArchivedChapter(null);
      return;
    }
    if (state?.activeChapter && viewingChapterId === state.activeChapter.id) {
      setViewingChapterId(null);
      setArchivedChapter(null);
      return;
    }
    setLoadingArchive(true);
    api
      .getChapterTranscript(storyId, viewingChapterId)
      .then(setArchivedChapter)
      .catch((err) => notify(err instanceof Error ? err.message : 'No se pudo cargar el capítulo.', 'error'))
      .finally(() => setLoadingArchive(false));
  }, [storyId, viewingChapterId]);

  useEffect(() => {
    if (isStreaming || isOpeningChapter) {
      bottomRef.current?.scrollIntoView({ behavior: 'smooth', block: 'end' });
    }
  }, [streamingNarratorText, openingStreamText, isStreaming, isOpeningChapter]);

  const activeChapter = state?.activeChapter ?? null;
  const displayedChapter = viewingChapterId ? archivedChapter : activeChapter;
  const isViewingReadOnly = Boolean(viewingChapterId);
  const isGeneratingImage = Boolean(activeImageGen);
  const isBusy = isStreaming || isGeneratingImage || isOpeningChapter;

  // Load persisted scene images for the currently displayed chapter (active or archived)
  useEffect(() => {
    if (!storyId || !displayedChapter?.id) {
      setImagesByTurnId({});
      return;
    }
    let cancelled = false;
    api
      .listChapterImages(storyId, displayedChapter.id)
      .then((list) => {
        if (cancelled) return;
        const grouped: Record<string, StoryImageDto[]> = {};
        for (const img of list) {
          if (img.status !== 'Ready' || !img.filePath) continue;
          if (!grouped[img.turnId]) grouped[img.turnId] = [];
          grouped[img.turnId].push(img);
        }
        setImagesByTurnId(grouped);
      })
      .catch(() => {
        if (!cancelled) setImagesByTurnId({});
      });
    return () => {
      cancelled = true;
    };
  }, [storyId, displayedChapter?.id]);

  const latestTurn = useMemo(() => {
    if (!activeChapter || activeChapter.turns.length === 0) return null;
    return activeChapter.turns[activeChapter.turns.length - 1];
  }, [activeChapter]);

  const activeSuggestions = latestTurn?.suggestions ?? [];

  const handleStopStream = () => {
    abortRef.current?.abort();
    abortRef.current = null;
    setIsStreaming(false);
    setIsRegenerating(false);
    setIsOpeningChapter(false);
    setPendingPlayerText(null);
    setStreamingNarratorText('');
    setOpeningStreamText('');
    setWaitingSuggestions(false);
  };

  const handleOpenChapter = async () => {
    if (!storyId || isOpeningChapter) return;
    abortRef.current?.abort();
    const ctrl = new AbortController();
    abortRef.current = ctrl;

    setIsOpeningChapter(true);
    setOpeningStreamText('');
    setLastCloseInfo(null);
    setLastMetrics(null);

    try {
      await api.openChapterStream(
        storyId,
        {
          title: newChapterTitle.trim() || undefined,
          openingSituation: newOpeningSituation.trim() || undefined,
          generateOpeningScene: generateOpening,
        },
        {
          signal: ctrl.signal,
          onToken: (delta) => setOpeningStreamText((prev) => prev + delta),
          onState: (nextState) => {
            setState(nextState);
            setViewingChapterId(null);
            setNewOpeningSituation('');
          },
          onError: (msg) => {
            notify(msg, 'error');
            void loadPlayState();
          },
        },
      );
    } catch (err) {
      if ((err as Error).name !== 'AbortError') {
        notify(err instanceof Error ? err.message : 'No se pudo abrir el capítulo.', 'error');
      }
    } finally {
      setIsOpeningChapter(false);
      setOpeningStreamText('');
      abortRef.current = null;
      setTimeout(() => composerRef.current?.focus(), 50);
    }
  };

  const handleSubmitTurn = async (textOverride?: string) => {
    if (!storyId || !activeChapter || isBusy) return;
    const text = (textOverride ?? playerInput).trim();
    if (!text) return;

    abortRef.current?.abort();
    const ctrl = new AbortController();
    abortRef.current = ctrl;

    setEditingLastTurn(false);
    setPlayerInput('');
    setPendingPlayerText(text);
    setStreamingNarratorText('');
    setIsStreaming(true);
    setWaitingSuggestions(false);

    try {
      await api.submitTurnStream(storyId, text, {
        signal: ctrl.signal,
        onToken: (delta) => setStreamingNarratorText((prev) => prev + delta),
        onTurn: ({ turn, budgetStatus, metrics }) => {
          setState((prev) => {
            if (!prev || !prev.activeChapter) return prev;
            return {
              ...prev,
              hasPendingReviewDraft: false,
              budgetStatus,
              activeChapter: {
                ...prev.activeChapter,
                turns: [...prev.activeChapter.turns, turn],
              },
            };
          });
          setLastMetrics(metrics);
          setPendingPlayerText(null);
          setStreamingNarratorText('');
          setIsStreaming(false);
          setWaitingSuggestions(true);
          setTimeout(() => composerRef.current?.focus(), 40);
        },
        onSuggestions: ({ turnId, suggestions }) => {
          setWaitingSuggestions(false);
          setState((prev) => {
            if (!prev || !prev.activeChapter) return prev;
            return {
              ...prev,
              activeChapter: {
                ...prev.activeChapter,
                turns: prev.activeChapter.turns.map((t) => (t.id === turnId ? { ...t, suggestions } : t)),
              },
            };
          });
        },
        onError: (msg) => {
          notify(msg, 'error');
          setPlayerInput(text);
          setPendingPlayerText(null);
          setStreamingNarratorText('');
          setIsStreaming(false);
          setWaitingSuggestions(false);
        },
      });
    } catch (err) {
      if ((err as Error).name !== 'AbortError') {
        notify(err instanceof Error ? err.message : 'Error al enviar el turno.', 'error');
        setPlayerInput(text);
      }
    } finally {
      setIsStreaming(false);
      setWaitingSuggestions(false);
      setPendingPlayerText(null);
      setStreamingNarratorText('');
      if (abortRef.current === ctrl) abortRef.current = null;
    }
  };

  const handleSaveEditLastTurn = async () => {
    if (!storyId || !editDraft.trim()) return;
    setSavingEdit(true);
    try {
      const res = await api.editLastTurn(storyId, editDraft.trim());
      setState((prev) => {
        if (!prev || !prev.activeChapter) return prev;
        return {
          ...prev,
          hasPendingReviewDraft: false,
          budgetStatus: res.budgetStatus,
          activeChapter: {
            ...prev.activeChapter,
            turns: prev.activeChapter.turns.map((t) => (t.id === res.turn.id ? res.turn : t)),
          },
        };
      });
      setEditingLastTurn(false);
      notify('Narración actualizada.', 'success');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo editar el turno.', 'error');
    } finally {
      setSavingEdit(false);
    }
  };

  const handleRegenerateLastTurn = async () => {
    if (!storyId || !activeChapter || !latestTurn || isBusy) return;
    abortRef.current?.abort();
    const ctrl = new AbortController();
    abortRef.current = ctrl;

    setEditingLastTurn(false);
    setIsStreaming(true);
    setIsRegenerating(true);
    setStreamingNarratorText('');
    setWaitingSuggestions(false);

    try {
      await api.regenerateLastTurnStream(storyId, {
        signal: ctrl.signal,
        onToken: (delta) => setStreamingNarratorText((prev) => prev + delta),
        onTurn: ({ turn, budgetStatus, metrics }) => {
          setState((prev) => {
            if (!prev || !prev.activeChapter) return prev;
            return {
              ...prev,
              hasPendingReviewDraft: false,
              budgetStatus,
              activeChapter: {
                ...prev.activeChapter,
                turns: prev.activeChapter.turns.map((t) => (t.id === turn.id ? turn : t)),
              },
            };
          });
          setImagesByTurnId((prev) => {
            if (!(turn.id in prev)) return prev;
            const next = { ...prev };
            delete next[turn.id];
            return next;
          });
          setLastMetrics(metrics);
          setIsStreaming(false);
          setIsRegenerating(false);
          setStreamingNarratorText('');
          setWaitingSuggestions(true);
        },
        onSuggestions: ({ turnId, suggestions }) => {
          setWaitingSuggestions(false);
          setState((prev) => {
            if (!prev || !prev.activeChapter) return prev;
            return {
              ...prev,
              activeChapter: {
                ...prev.activeChapter,
                turns: prev.activeChapter.turns.map((t) => (t.id === turnId ? { ...t, suggestions } : t)),
              },
            };
          });
        },
        onError: (msg) => {
          notify(msg, 'error');
          setIsStreaming(false);
          setIsRegenerating(false);
          setStreamingNarratorText('');
        },
      });
    } catch (err) {
      if ((err as Error).name !== 'AbortError') {
        notify(err instanceof Error ? err.message : 'No se pudo regenerar la respuesta.', 'error');
      }
    } finally {
      setIsStreaming(false);
      setIsRegenerating(false);
      setWaitingSuggestions(false);
      setStreamingNarratorText('');
      if (abortRef.current === ctrl) abortRef.current = null;
    }
  };

  const handleConfirmRewind = async () => {
    if (!storyId || !rewindTarget) return;
    setRewinding(true);
    try {
      const res = await api.rewindToTurn(storyId, rewindTarget.turnNumber);
      setState((prev) => {
        if (!prev || !prev.activeChapter) return prev;
        return {
          ...prev,
          hasPendingReviewDraft: false,
          budgetStatus: res.budgetStatus,
          activeChapter: {
            ...prev.activeChapter,
            turns: res.turns,
          },
        };
      });
      const keptIds = new Set(res.turns.map((t) => t.id));
      setImagesByTurnId((prev) => {
        const next: Record<string, StoryImageDto[]> = {};
        for (const [tid, imgs] of Object.entries(prev)) {
          if (keptIds.has(tid)) next[tid] = imgs;
        }
        return next;
      });
      notify(`Rebobinado al turno ${rewindTarget.turnNumber} (${res.discardedCount} turno(s) descartado(s)).`, 'success');
      setRewindTarget(null);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo rebobinar.', 'error');
    } finally {
      setRewinding(false);
    }
  };

  const handleReopenLatest = async () => {
    if (!storyId) return;
    setReopening(true);
    try {
      const reopenedState = await api.reopenLatestChapter(storyId);
      setState(reopenedState);
      setViewingChapterId(null);
      setLastCloseInfo(null);
      setLastMetrics(null);
      setReopenConfirmOpen(false);
      notify('Último capítulo reabierto. Se revirtieron sus cambios en memoria.', 'success');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo reabrir el capítulo.', 'error');
    } finally {
      setReopening(false);
    }
  };

  const handleChapterCommitted = async (result: CommitCloseChapterResponse) => {
    setCloseModalOpen(false);
    setLastCloseInfo(result);
    setViewingChapterId(null);
    await loadPlayState();
  };

  const upsertTurnImage = (turnId: string, img: StoryImageDto) => {
    if (img.status !== 'Ready' || !img.filePath) return;
    setImagesByTurnId((prev) => {
      const existing = prev[turnId] ?? [];
      const idx = existing.findIndex((item) => item.id === img.id);
      const nextList = idx >= 0 ? existing.map((item) => (item.id === img.id ? img : item)) : [...existing, img];
      return { ...prev, [turnId]: nextList };
    });
  };

  const handleIllustrateTurn = async (turn: PlayTurnDto) => {
    if (!storyId || !activeChapter || isBusy || isViewingReadOnly) return;

    imageAbortRef.current?.abort();
    const ctrl = new AbortController();
    imageAbortRef.current = ctrl;

    setEditingLastTurn(false);
    setActiveImageGen({
      turnId: turn.id,
      chapterId: activeChapter.id,
      phase: 'SavingKvCache',
      phaseMessage: 'Preparando ilustración de escena...',
      currentStep: null,
      totalSteps: null,
      progressMessage: null,
      promptInfo: null,
      startedAtMs: Date.now(),
      imageDelivered: false,
      cancelling: false,
    });

    try {
      await api.generateTurnImageStream(
        storyId,
        activeChapter.id,
        turn.id,
        {},
        {
          signal: ctrl.signal,
          onPhase: (ev) => {
            setActiveImageGen((prev) =>
              prev && prev.turnId === turn.id
                ? { ...prev, phase: ev.phase, phaseMessage: ev.message }
                : prev,
            );
          },
          onPrompt: (ev) => {
            setActiveImageGen((prev) =>
              prev && prev.turnId === turn.id ? { ...prev, promptInfo: ev } : prev,
            );
          },
          onProgress: (ev) => {
            setActiveImageGen((prev) =>
              prev && prev.turnId === turn.id
                ? {
                    ...prev,
                    currentStep: ev.currentStep,
                    totalSteps: ev.totalSteps,
                    progressMessage: ev.message,
                  }
                : prev,
            );
          },
          onImage: (img) => {
            upsertTurnImage(turn.id, img);
            setActiveImageGen((prev) =>
              prev && prev.turnId === turn.id
                ? {
                    ...prev,
                    imageDelivered: true,
                    phase: 'RestoringTextModel',
                    phaseMessage: 'Imagen lista. Restaurando narrador en GPU...',
                  }
                : prev,
            );
          },
          onDone: (img) => {
            upsertTurnImage(turn.id, img);
            setActiveImageGen(null);
            notify('Ilustración de escena lista.', 'success');
          },
          onCancelled: (payload) => {
            setActiveImageGen(null);
            notify(payload?.message || 'Generación de imagen cancelada.', 'info');
          },
          onError: (msg) => {
            setActiveImageGen(null);
            notify(msg || 'Error al generar la ilustración.', 'error');
          },
        },
      );
    } catch (err) {
      if ((err as Error).name !== 'AbortError') {
        notify(err instanceof Error ? err.message : 'No se pudo generar la ilustración.', 'error');
        void loadPlayState();
      }
    } finally {
      setActiveImageGen((prev) => (prev && prev.turnId === turn.id ? null : prev));
      if (imageAbortRef.current === ctrl) imageAbortRef.current = null;
    }
  };

  const handleCancelImageGen = async () => {
    if (!storyId || !activeImageGen || activeImageGen.cancelling) return;
    const { chapterId, turnId } = activeImageGen;
    setActiveImageGen((prev) => (prev ? { ...prev, cancelling: true } : prev));
    try {
      await api.cancelTurnImage(storyId, chapterId, turnId);
    } catch {
      imageAbortRef.current?.abort();
      imageAbortRef.current = null;
      setActiveImageGen(null);
      notify('Generación de imagen cancelada.', 'info');
    }
  };

  const handleDeleteTurnImage = async (turnId: string, img: StoryImageDto) => {
    if (!storyId || !activeChapter || isBusy) return;
    setDeletingImageId(img.id);
    try {
      await api.deleteTurnImage(storyId, activeChapter.id, turnId, img.id);
      setImagesByTurnId((prev) => {
        const remaining = (prev[turnId] ?? []).filter((item) => item.id !== img.id);
        if (remaining.length === 0) {
          const next = { ...prev };
          delete next[turnId];
          return next;
        }
        return { ...prev, [turnId]: remaining };
      });
      if (lightboxItem?.image.id === img.id) setLightboxItem(null);
      notify('Ilustración eliminada.', 'info');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo eliminar la ilustración.', 'error');
    } finally {
      setDeletingImageId(null);
    }
  };

  if (loading) {
    return <div className="al-card al-card--solid">Cargando mesa de juego...</div>;
  }

  if (!state) {
    return (
      <EmptyState
        icon={<BookOpen size={38} />}
        title="Historia no encontrada"
        description="No se pudo cargar la sesión de juego para esta historia."
        action={
          <Link to="/stories" className="al-btn al-btn--outline">
            Volver a Historias
          </Link>
        }
      />
    );
  }

  const budget = state.budgetStatus;
  const budgetPct = budget ? Math.min(100, Math.round(budget.usageRatio * 100)) : 0;
  const budgetTone = budget?.isNearLimit ? 'coral' : budget?.isWarning ? 'gold' : 'aqua';

  return (
    <div className="al-play-shell">
      {/* Top Play Toolbar */}
      <div className="al-play-bar al-card">
        <div className="al-row" style={{ gap: 10, flexWrap: 'wrap' }}>
          <Link to={`/stories/${state.story.id}`} className="al-btn al-btn--ghost al-btn--sm">
            <ArrowLeft size={15} />
            Resumen
          </Link>
          <div className="al-play-bar__meta">
            <span className="al-play-bar__story">{state.story.title}</span>
            {displayedChapter ? (
              <Badge tone={displayedChapter.status === 'Open' ? 'aqua' : 'sea'}>
                Cap. {displayedChapter.number}
                {displayedChapter.title ? ` · ${displayedChapter.title}` : ''}
                {isViewingReadOnly ? ' (Lectura)' : ''}
              </Badge>
            ) : (
              <Badge tone="gold">Listo para capítulo {state.nextChapterNumber}</Badge>
            )}
          </div>
        </div>

        <div className="al-row" style={{ gap: 8, flexWrap: 'wrap' }}>
          {state.chapters.length > 0 && (
            <label className="al-row" style={{ gap: 6 }}>
              <History size={14} color="var(--text-secondary)" />
              <select
                aria-label="Cambiar capítulo visible"
                className="al-select al-select--compact"
                value={viewingChapterId ?? activeChapter?.id ?? '__new__'}
                disabled={isBusy}
                onChange={(e) => {
                  const val = e.target.value;
                  if (val === '__new__' || (activeChapter && val === activeChapter.id)) {
                    setViewingChapterId(null);
                  } else {
                    setViewingChapterId(val);
                  }
                }}
              >
                {activeChapter ? (
                  <option value={activeChapter.id}>
                    Cap. {activeChapter.number} (En curso)
                  </option>
                ) : (
                  <option value="__new__">Nuevo capítulo {state.nextChapterNumber}</option>
                )}
                {state.chapters
                  .filter((c) => c.status === 'Closed')
                  .map((c) => (
                    <option key={c.id} value={c.id}>
                      Cap. {c.number}: {c.title || 'Sin título'} (Cerrado)
                    </option>
                  ))}
              </select>
            </label>
          )}

          <Link
            to={`/stories/${state.story.id}/manage`}
            className="al-btn al-btn--ghost al-btn--sm"
            title="Abrir inspector con secretos y objetivos del narrador"
          >
            <ShieldAlert size={14} />
            Gestionar
          </Link>

          {activeChapter && !isViewingReadOnly && (
            <button
              type="button"
              className="al-btn al-btn--secondary al-btn--sm"
              disabled={isBusy}
              onClick={() => setCloseModalOpen(true)}
            >
              <Check size={14} />
              {state.hasPendingReviewDraft ? 'Continuar revisión de cierre' : 'Cerrar capítulo'}
            </button>
          )}

          {state.canReopenLatest && !isViewingReadOnly && (
            <button
              type="button"
              className="al-btn al-btn--outline al-btn--sm"
              onClick={() => setReopenConfirmOpen(true)}
            >
              <Undo2 size={14} />
              Reabrir último capítulo
            </button>
          )}
        </div>
      </div>

      {/* Context Budget Strip (shown when active chapter is open) */}
      {activeChapter && !isViewingReadOnly && budget && (
        <div className={`al-budget-strip al-budget-strip--${budgetTone}`}>
          <div className="al-row-between" style={{ gap: 12, flexWrap: 'wrap' }}>
            <div className="al-row" style={{ gap: 8 }}>
              <span className="eyebrow">PRESUPUESTO DE CONTEXTO</span>
              <span className="al-budget-strip__nums">
                ~{formatTokens(budget.estimatedUsedTokens)} / {formatTokens(budget.chapterTokenBudget)} tokens ({budgetPct}%)
              </span>
              {budget.isNearLimit ? (
                <Badge tone="danger">
                  <AlertTriangle size={11} />
                  Límite muy cercano: cierra el capítulo pronto
                </Badge>
              ) : budget.isWarning ? (
                <Badge tone="gold">
                  <AlertTriangle size={11} />
                  Más del 80% usado: considera cerrar el capítulo
                </Badge>
              ) : null}
            </div>
            <div className="al-row" style={{ gap: 8 }}>
              {lastMetrics && lastMetrics.promptTokens > 0 && (
                <span className="al-field__hint">
                  Último turno: {lastMetrics.cacheHitPercent}% caché KV
                  {lastMetrics.timeToFirstTokenMs > 0
                    ? ` · ${(lastMetrics.timeToFirstTokenMs / 1000).toFixed(1)}s TTFT`
                    : ''}
                  {lastMetrics.completionTokensPerSecond > 0
                    ? ` · ${lastMetrics.completionTokensPerSecond.toFixed(1)} tok/s`
                    : ''}
                  {' · '}
                  {(lastMetrics.durationMs / 1000).toFixed(1)}s
                </span>
              )}
              <Badge tone={state.llmReachable ? 'sea' : 'danger'}>
                {state.llmReachable ? 'LLM listo' : 'LLM sin conexión'}
              </Badge>
              <Badge tone={state.comfyUiReachable ? 'sea' : 'neutral'}>
                {state.comfyUiReachable ? 'ComfyUI listo' : 'ComfyUI sin conexión'}
              </Badge>
            </div>
          </div>
          <div className="al-budget-bar" role="progressbar" aria-valuenow={budgetPct} aria-valuemin={0} aria-valuemax={100}>
            <div className={`al-budget-bar__fill al-budget-bar__fill--${budgetTone}`} style={{ width: `${budgetPct}%` }} />
          </div>
        </div>
      )}

      {/* Main Play Stage */}
      {loadingArchive ? (
        <div className="al-card al-card--solid">Cargando transcripción del capítulo...</div>
      ) : !displayedChapter ? (
        /* No open chapter -> Start next chapter card */
        <div className="al-stack">
          {lastCloseInfo && (
            <div className="al-card al-card--solid al-closed-banner">
              <div className="al-row-between" style={{ gap: 12 }}>
                <div>
                  <div className="eyebrow">CAPÍTULO {lastCloseInfo.closedChapter.number} CERRADO</div>
                  <h3 className="al-card__title" style={{ marginTop: 4 }}>
                    Memoria consolidada para el capítulo {lastCloseInfo.nextChapterNumber}
                  </h3>
                </div>
                <Badge tone="sea">Guardado en SQLite</Badge>
              </div>
              {lastCloseInfo.closedChapter.summary && (
                <p style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)', lineHeight: 1.6 }}>
                  {lastCloseInfo.closedChapter.summary}
                </p>
              )}
              {lastCloseInfo.hiddenChangeCount > 0 && (
                <div className="al-field__hint">
                  Además se registraron {lastCloseInfo.hiddenChangeCount} cambio(s) interno(s) sin spoilers.
                </div>
              )}
            </div>
          )}

          <section className="al-card al-open-chapter-card">
            <div className="al-card__header">
              <div>
                <div className="eyebrow">PREPARAR SESIÓN</div>
                <h2 style={{ fontSize: 'var(--text-2xl)', marginTop: 4 }}>
                  Abrir capítulo {state.nextChapterNumber}
                </h2>
              </div>
              <Badge tone="aqua">{state.story.language.toUpperCase()}</Badge>
            </div>

            <p style={{ fontSize: 'var(--text-base)', color: 'var(--text-secondary)', lineHeight: 1.6 }}>
              {state.nextChapterNumber === 1
                ? 'Inicia el primer capítulo de la historia. El narrador usará la premisa, el protagonista y los personajes/lugares configurados.'
                : 'El motor cargará automáticamente el resumen de los capítulos anteriores y la memoria seleccionada dentro del presupuesto de 10K tokens.'}
            </p>

            <div className="al-grid--two">
              <div className="al-field">
                <label className="al-field__label" htmlFor="al-new-ch-title">
                  Título del capítulo (opcional)
                </label>
                <input
                  id="al-new-ch-title"
                  className="al-input"
                  value={newChapterTitle}
                  onChange={(e) => setNewChapterTitle(e.target.value)}
                  placeholder={`Capítulo ${state.nextChapterNumber}`}
                  disabled={isOpeningChapter}
                />
              </div>
              <div className="al-field">
                <label className="al-field__label" htmlFor="al-new-ch-sit">
                  Situación inicial (opcional)
                </label>
                <input
                  id="al-new-ch-sit"
                  className="al-input"
                  value={newOpeningSituation}
                  onChange={(e) => setNewOpeningSituation(e.target.value)}
                  placeholder="Dejar vacío para continuar desde el estado actual"
                  disabled={isOpeningChapter}
                />
              </div>
            </div>

            <label className="al-switch-row" style={{ cursor: 'pointer' }}>
              <div>
                <div className="al-field__label">Generar escena inicial automáticamente</div>
                <div className="al-field__hint">
                  El narrador abrirá la escena en streaming para que puedas responder de inmediato.
                </div>
              </div>
              <input
                type="checkbox"
                checked={generateOpening}
                onChange={(e) => setGenerateOpening(e.target.checked)}
                disabled={isOpeningChapter}
              />
            </label>

            {isOpeningChapter && openingStreamText && (
              <div className="al-turn al-turn--narrator">
                <div className="eyebrow">NARRADOR · ABRIENDO ESCENA</div>
                <div className="al-prose">
                  {renderParagraphs(openingStreamText)}
                  <span className="al-cursor" />
                </div>
              </div>
            )}

            <div className="al-row-between" style={{ gap: 12, flexWrap: 'wrap' }}>
              {state.canReopenLatest ? (
                <button
                  type="button"
                  className="al-btn al-btn--outline"
                  onClick={() => setReopenConfirmOpen(true)}
                  disabled={isOpeningChapter}
                >
                  <Undo2 size={15} />
                  Reabrir capítulo anterior (deshacer cierre)
                </button>
              ) : (
                <span />
              )}

              <div className="al-row" style={{ gap: 8 }}>
                {isOpeningChapter && (
                  <button type="button" className="al-btn al-btn--outline" onClick={handleStopStream}>
                    <Square size={14} />
                    Detener
                  </button>
                )}
                <button
                  type="button"
                  className="al-btn al-btn--primary"
                  onClick={handleOpenChapter}
                  disabled={isOpeningChapter}
                >
                  {isOpeningChapter ? <Loader2 size={15} className="al-spin" /> : <Play size={15} />}
                  {isOpeningChapter ? 'Abriendo capítulo...' : `Iniciar capítulo ${state.nextChapterNumber}`}
                </button>
              </div>
            </div>
          </section>
        </div>
      ) : (
        /* Transcript + Interactive Composer */
        <div className="al-play-body">
          <div className="al-transcript">
            {displayedChapter.openingSituation && (
              <div className="al-opening-card">
                <div className="eyebrow">SITUACIÓN DEL CAPÍTULO {displayedChapter.number}</div>
                <p>{displayedChapter.openingSituation}</p>
              </div>
            )}

            {isViewingReadOnly && displayedChapter.summary && (
              <div className="al-opening-card al-opening-card--summary">
                <div className="eyebrow">RESUMEN DEL CAPÍTULO CERRADO</div>
                <p>{displayedChapter.summary}</p>
              </div>
            )}

            {displayedChapter.turns.length === 0 && !pendingPlayerText && (
              <div className="al-card al-card--solid" style={{ textAlign: 'center', padding: 'var(--space-8)' }}>
                <div className="eyebrow">CAPÍTULO LISTO</div>
                <h3 className="al-card__title" style={{ marginTop: 6 }}>
                  Escribe tu primera acción para comenzar la escena
                </h3>
                <p className="al-field__hint" style={{ marginTop: 6 }}>
                  Puedes describir qué hace o dice {state.protagonist?.name ?? 'tu protagonista'} en el cuadro inferior.
                </p>
              </div>
            )}

            {displayedChapter.turns.map((turn, idx) => {
              const isLatest = !isViewingReadOnly && idx === displayedChapter.turns.length - 1;
              const isBeingRegenerated = isLatest && isRegenerating;
              const turnImages = imagesByTurnId[turn.id] ?? [];
              const turnGen = activeImageGen?.turnId === turn.id ? activeImageGen : null;
              const turnLabel = turn.turnNumber === 0 ? 'Escena inicial' : `Turno ${turn.turnNumber}`;
              return (
                <article key={turn.id} className="al-turn-group">
                  {turn.playerText && (
                    <div className="al-turn al-turn--player">
                      <div className="al-turn__head">
                        <span className="al-avatar al-avatar--sm">
                          {getInitials(state.protagonist?.name ?? 'P')}
                        </span>
                        <span className="al-turn__who">{state.protagonist?.name ?? 'Protagonista'}</span>
                        <span className="al-turn__num">Turno {turn.turnNumber}</span>
                      </div>
                      <div className="al-prose al-prose--player">{renderParagraphs(turn.playerText)}</div>
                    </div>
                  )}

                  <div className="al-turn al-turn--narrator">
                    <div className="al-turn__head">
                      <span className="eyebrow">
                        {turn.turnNumber === 0 ? 'ESCENA INICIAL' : `NARRADOR · TURNO ${turn.turnNumber}`}
                      </span>
                      {turn.discardedReplyCount > 0 && (
                        <Badge>{turn.discardedReplyCount} versión(es) anterior(es)</Badge>
                      )}
                    </div>

                    {isLatest && editingLastTurn ? (
                      <div className="al-stack" style={{ gap: 10 }}>
                        <textarea
                          className="al-textarea"
                          rows={6}
                          value={editDraft}
                          onChange={(e) => setEditDraft(e.target.value)}
                          disabled={savingEdit}
                        />
                        <div className="al-row" style={{ justifyContent: 'flex-end', gap: 8 }}>
                          <button
                            type="button"
                            className="al-btn al-btn--ghost al-btn--sm"
                            onClick={() => setEditingLastTurn(false)}
                            disabled={savingEdit}
                          >
                            <X size={13} />
                            Cancelar
                          </button>
                          <button
                            type="button"
                            className="al-btn al-btn--primary al-btn--sm"
                            onClick={handleSaveEditLastTurn}
                            disabled={savingEdit || !editDraft.trim()}
                          >
                            {savingEdit ? <Loader2 size={13} className="al-spin" /> : <Check size={13} />}
                            Guardar edición
                          </button>
                        </div>
                      </div>
                    ) : isBeingRegenerated ? (
                      <div className="al-prose">
                        {streamingNarratorText ? renderParagraphs(streamingNarratorText) : <p>Regenerando escena...</p>}
                        <span className="al-cursor" />
                      </div>
                    ) : (
                      <div className="al-prose">{renderParagraphs(turn.narratorText)}</div>
                    )}

                    {/* Inline generated scene images + live GPU swap progress */}
                    {turnImages.length > 0 && (
                      <TurnSceneGallery
                        images={turnImages}
                        readOnly={isViewingReadOnly}
                        busy={isBusy}
                        comfyReachable={state.comfyUiReachable}
                        deletingImageId={deletingImageId}
                        onOpenLightbox={(image) => setLightboxItem({ image, turnLabel })}
                        onRegenerate={() => void handleIllustrateTurn(turn)}
                        onDelete={(img) => void handleDeleteTurnImage(turn.id, img)}
                      />
                    )}

                    {turnGen && (
                      <TurnImageProgressCard active={turnGen} onCancel={() => void handleCancelImageGen()} />
                    )}

                    {/* Per-turn action bar */}
                    {!isViewingReadOnly && !editingLastTurn && !isStreaming && (
                      <div className="al-turn__actions">
                        {isLatest ? (
                          <>
                            <button
                              type="button"
                              className="al-btn al-btn--ghost al-btn--sm"
                              disabled={isBusy}
                              onClick={() => {
                                setEditDraft(turn.narratorText);
                                setEditingLastTurn(true);
                              }}
                            >
                              <Edit3 size={13} />
                              Editar
                            </button>
                            <button
                              type="button"
                              className="al-btn al-btn--ghost al-btn--sm"
                              disabled={isBusy}
                              onClick={handleRegenerateLastTurn}
                            >
                              <RefreshCw size={13} />
                              Regenerar
                            </button>
                          </>
                        ) : (
                          <button
                            type="button"
                            className="al-btn al-btn--ghost al-btn--sm"
                            disabled={isBusy}
                            onClick={() => setRewindTarget(turn)}
                          >
                            <RotateCcw size={13} />
                            Rebobinar hasta aquí
                          </button>
                        )}
                        <button
                          type="button"
                          className="al-btn al-btn--ghost al-btn--sm"
                          disabled={isBusy || !state.comfyUiReachable}
                          onClick={() => void handleIllustrateTurn(turn)}
                          title={
                            !state.comfyUiReachable
                              ? 'ComfyUI no está conectado. Inícialo antes de ilustrar una escena.'
                              : turnImages.length > 0
                                ? 'Generar una nueva ilustración realista para este turno'
                                : 'Ilustrar esta escena con coherencia de retrato y localización'
                          }
                        >
                          <ImagePlus size={13} />
                          {turnImages.length > 0 ? 'Ilustrar otra' : 'Ilustrar escena'}
                        </button>
                      </div>
                    )}
                  </div>
                </article>
              );
            })}

            {/* Live streaming turn bubble */}
            {pendingPlayerText && (
              <article className="al-turn-group">
                <div className="al-turn al-turn--player">
                  <div className="al-turn__head">
                    <span className="al-avatar al-avatar--sm">
                      {getInitials(state.protagonist?.name ?? 'P')}
                    </span>
                    <span className="al-turn__who">{state.protagonist?.name ?? 'Protagonista'}</span>
                    <span className="al-turn__num">Enviando...</span>
                  </div>
                  <div className="al-prose al-prose--player">{renderParagraphs(pendingPlayerText)}</div>
                </div>

                <div className="al-turn al-turn--narrator">
                  <div className="al-turn__head">
                    <span className="eyebrow">NARRADOR · ESCRIBIENDO</span>
                  </div>
                  <div className="al-prose">
                    {streamingNarratorText ? renderParagraphs(streamingNarratorText) : <p>Pensando la siguiente escena...</p>}
                    <span className="al-cursor" />
                  </div>
                </div>
              </article>
            )}

            <div ref={bottomRef} />
          </div>

          {/* Sticky Composer + Non-blocking Suggestions */}
          {!isViewingReadOnly && activeChapter && (
            <div className="al-composer-dock">
              {activeImageGen && (
                <div className="al-composer-lock-banner">
                  <div className="al-row" style={{ gap: 8 }}>
                    <Loader2 size={14} className="al-spin" />
                    <span>
                      {activeImageGen.cancelling
                        ? 'Cancelando ilustración y restaurando narrador...'
                        : activeImageGen.imageDelivered
                          ? 'Imagen lista. Restaurando narrador en GPU para continuar...'
                          : `${activeImageGen.phaseMessage} La entrada de turnos está pausada temporalmente.`}
                    </span>
                  </div>
                  {!activeImageGen.imageDelivered && (
                    <button
                      type="button"
                      className="al-btn al-btn--outline al-btn--sm"
                      onClick={() => void handleCancelImageGen()}
                      disabled={activeImageGen.cancelling}
                    >
                      <Square size={12} />
                      Cancelar
                    </button>
                  )}
                </div>
              )}

              {/* Clickable suggestions strip */}
              {(activeSuggestions.length > 0 || waitingSuggestions) && !isBusy && (
                <div className="al-suggestions">
                  <span className="al-suggestions__label">
                    <Sparkles size={13} />
                    {waitingSuggestions ? 'Preparando sugerencias...' : 'Sugerencias:'}
                  </span>
                  {activeSuggestions.map((sug, i) => (
                    <button
                      key={i}
                      type="button"
                      className="al-suggestion-chip"
                      title="Clic para copiar al cuadro de texto (Mayús+Clic para enviar directamente)"
                      onClick={(e) => {
                        if (e.shiftKey) {
                          void handleSubmitTurn(sug);
                        } else {
                          setPlayerInput(sug);
                          composerRef.current?.focus();
                        }
                      }}
                    >
                      {sug}
                    </button>
                  ))}
                </div>
              )}

              <div className="al-composer">
                <textarea
                  ref={composerRef}
                  className="al-composer__input"
                  rows={2}
                  value={playerInput}
                  onChange={(e) => setPlayerInput(e.target.value)}
                  onKeyDown={(e) => {
                    if (e.key === 'Enter' && !e.shiftKey) {
                      e.preventDefault();
                      void handleSubmitTurn();
                    }
                  }}
                  placeholder={
                    isGeneratingImage
                      ? 'Esperando a que termine la ilustración de escena...'
                      : `¿Qué hace o dice ${state.protagonist?.name ?? 'tu protagonista'}?`
                  }
                  disabled={isBusy}
                />
                {isStreaming ? (
                  <button
                    type="button"
                    className="al-btn al-btn--outline"
                    onClick={handleStopStream}
                  >
                    <Square size={15} />
                    Detener
                  </button>
                ) : (
                  <button
                    type="button"
                    className="al-btn al-btn--primary"
                    onClick={() => void handleSubmitTurn()}
                    disabled={isBusy || !playerInput.trim()}
                  >
                    <Send size={15} />
                    Enviar
                  </button>
                )}
              </div>
              <div className="al-field__hint" style={{ fontSize: '11px' }}>
                Enter para enviar · Mayús+Enter para salto de línea
              </div>
            </div>
          )}

          {isViewingReadOnly && (
            <div className="al-composer-dock" style={{ textAlign: 'center' }}>
              <div className="al-row-between">
                <span className="al-field__hint">
                  Estás leyendo un capítulo cerrado en modo solo lectura.
                </span>
                <button
                  type="button"
                  className="al-btn al-btn--outline al-btn--sm"
                  onClick={() => setViewingChapterId(null)}
                >
                  Volver a la sesión actual
                </button>
              </div>
            </div>
          )}
        </div>
      )}

      {/* Rewind confirmation */}
      <Dialog
        open={Boolean(rewindTarget)}
        onClose={() => !rewinding && setRewindTarget(null)}
        eyebrow="REBOBINAR CAPÍTULO"
        title={`¿Rebobinar hasta el turno ${rewindTarget?.turnNumber ?? 0}?`}
        footer={
          <>
            <button
              type="button"
              className="al-btn al-btn--ghost"
              onClick={() => setRewindTarget(null)}
              disabled={rewinding}
            >
              Cancelar
            </button>
            <button
              type="button"
              className="al-btn al-btn--danger"
              onClick={handleConfirmRewind}
              disabled={rewinding}
            >
              {rewinding ? <Loader2 size={14} className="al-spin" /> : <RotateCcw size={14} />}
              {rewinding ? 'Rebobinando...' : 'Rebobinar'}
            </button>
          </>
        }
      >
        <p style={{ fontSize: 'var(--text-base)', color: 'var(--text-secondary)', lineHeight: 1.6 }}>
          Se descartarán todos los turnos posteriores a este punto dentro del capítulo actual. Esta acción no afecta a
          capítulos ya cerrados.
        </p>
      </Dialog>

      {/* Reopen latest closed chapter confirmation */}
      <Dialog
        open={reopenConfirmOpen}
        onClose={() => !reopening && setReopenConfirmOpen(false)}
        eyebrow="DESHACER CIERRE DE CAPÍTULO"
        title="¿Reabrir el último capítulo cerrado?"
        footer={
          <>
            <button
              type="button"
              className="al-btn al-btn--ghost"
              onClick={() => setReopenConfirmOpen(false)}
              disabled={reopening}
            >
              Cancelar
            </button>
            <button
              type="button"
              className="al-btn al-btn--danger"
              onClick={handleReopenLatest}
              disabled={reopening}
            >
              {reopening ? <Loader2 size={14} className="al-spin" /> : <Undo2 size={14} />}
              {reopening ? 'Reabriendo...' : 'Reabrir y revertir'}
            </button>
          </>
        }
      >
        <p style={{ fontSize: 'var(--text-base)', color: 'var(--text-secondary)', lineHeight: 1.6 }}>
          Se revertirán de forma atómica todos los hechos, eventos, cambios de reparto, objetivos y conflictos aplicados
          al cerrar ese capítulo, devolviéndolo al estado abierto para seguir editándolo o jugando.
        </p>
      </Dialog>

      {/* Scene Image Lightbox */}
      <SceneImageLightbox
        image={lightboxItem?.image ?? null}
        turnLabel={lightboxItem?.turnLabel ?? ''}
        onClose={() => setLightboxItem(null)}
      />

      {/* End-of-chapter Review Modal */}
      {activeChapter && (
        <ChapterCloseReviewModal
          open={closeModalOpen}
          storyId={state.story.id}
          chapterNumber={activeChapter.number}
          chapterTitle={activeChapter.title}
          hasPendingDraft={state.hasPendingReviewDraft}
          onClose={() => setCloseModalOpen(false)}
          onCommitted={handleChapterCommitted}
        />
      )}
    </div>
  );
}
