import { useEffect, useState } from 'react';
import {
  Check,
  ChevronDown,
  ChevronUp,
  Code2,
  Copy,
  ExternalLink,
  Loader2,
  Maximize2,
  RefreshCw,
  Square,
  Trash2,
  X,
} from 'lucide-react';
import { getImageUrl } from '../api/client';
import type { ImagePromptEvent, StoryImageDto } from '../api/types';
import { Badge } from './ui';

export interface ActiveImageGenState {
  turnId: string;
  chapterId: string;
  phase: string;
  phaseMessage: string;
  currentStep: number | null;
  totalSteps: number | null;
  progressMessage: string | null;
  promptInfo: ImagePromptEvent | null;
  startedAtMs: number;
  imageDelivered: boolean;
  cancelling: boolean;
}

const PIPELINE_STAGES = [
  { key: 'prompt', label: 'Prompt visual' },
  { key: 'swap', label: 'Cambio GPU' },
  { key: 'render', label: 'Render ComfyUI' },
  { key: 'restore', label: 'Restaurando narrador' },
] as const;

function getActiveStageIndex(phase: string): number {
  switch (phase) {
    case 'SavingKvCache':
    case 'BuildingVisualPrompt':
      return 0;
    case 'UnloadingTextModel':
      return 1;
    case 'GeneratingImage':
      return 2;
    case 'RestoringTextModel':
    case 'Completed':
      return 3;
    default:
      return 0;
  }
}

function formatDurationSec(ms: number | null | undefined): string | null {
  if (!ms || ms <= 0) return null;
  return `${(ms / 1000).toFixed(1)}s`;
}

export function TurnImageProgressCard({
  active,
  onCancel,
}: {
  active: ActiveImageGenState;
  onCancel: () => void;
}) {
  const [elapsedSec, setElapsedSec] = useState(() =>
    Math.max(0, Math.floor((Date.now() - active.startedAtMs) / 1000)),
  );
  const [devOpen, setDevOpen] = useState(false);

  useEffect(() => {
    const timer = window.setInterval(() => {
      setElapsedSec(Math.max(0, Math.floor((Date.now() - active.startedAtMs) / 1000)));
    }, 1000);
    return () => window.clearInterval(timer);
  }, [active.startedAtMs]);

  const stageIdx = getActiveStageIndex(active.phase);
  const stepPct =
    active.currentStep !== null && active.totalSteps && active.totalSteps > 0
      ? Math.min(100, Math.round((active.currentStep / active.totalSteps) * 100))
      : null;

  return (
    <div className={`al-scene-progress ${active.imageDelivered ? 'al-scene-progress--restoring' : ''}`}>
      <div className="al-row-between" style={{ gap: 10, flexWrap: 'wrap' }}>
        <div className="al-row" style={{ gap: 8 }}>
          <Loader2 size={15} className="al-spin" color="var(--aqua-700)" />
          <span className="al-scene-progress__title">
            {active.cancelling
              ? 'Cancelando ilustración y restaurando GPU...'
              : active.phaseMessage || 'Preparando ilustración de escena...'}
          </span>
        </div>
        <div className="al-row" style={{ gap: 8 }}>
          <span className="al-field__hint">{elapsedSec}s</span>
          {!active.imageDelivered && (
            <button
              type="button"
              className="al-btn al-btn--outline al-btn--sm"
              onClick={onCancel}
              disabled={active.cancelling}
            >
              <Square size={12} />
              {active.cancelling ? 'Cancelando...' : 'Cancelar'}
            </button>
          )}
        </div>
      </div>

      {/* 4-step pipeline indicator */}
      <div className="al-scene-steps" aria-label="Progreso de generación de imagen">
        {PIPELINE_STAGES.map((stage, idx) => {
          const stateClass =
            idx < stageIdx ? 'is-done' : idx === stageIdx ? 'is-active' : 'is-pending';
          return (
            <div key={stage.key} className={`al-scene-step ${stateClass}`}>
              <span className="al-scene-step__dot">
                {idx < stageIdx ? <Check size={10} /> : idx + 1}
              </span>
              <span className="al-scene-step__label">{stage.label}</span>
            </div>
          );
        })}
      </div>

      {/* ComfyUI sampling progress bar */}
      {stepPct !== null && !active.imageDelivered && (
        <div className="al-stack" style={{ gap: 4 }}>
          <div className="al-row-between">
            <span className="al-field__hint">
              {active.progressMessage || 'Muestreando en ComfyUI...'}
            </span>
            <span className="al-budget-strip__nums">
              Paso {active.currentStep} / {active.totalSteps} ({stepPct}%)
            </span>
          </div>
          <div className="al-budget-bar" role="progressbar" aria-valuenow={stepPct} aria-valuemin={0} aria-valuemax={100}>
            <div className="al-budget-bar__fill al-budget-bar__fill--aqua" style={{ width: `${stepPct}%` }} />
          </div>
        </div>
      )}

      {/* Live dev-mode prompt preview as soon as VisualPromptBuilder finishes */}
      {active.promptInfo && (
        <div>
          <button
            type="button"
            className="al-btn al-btn--ghost al-btn--sm"
            onClick={() => setDevOpen((prev) => !prev)}
          >
            <Code2 size={13} />
            Prompt visual generado (dev)
            {devOpen ? <ChevronUp size={13} /> : <ChevronDown size={13} />}
          </button>
          {devOpen && (
            <div className="al-dev-drawer" style={{ marginTop: 8 }}>
              <div className="al-dev-drawer__section">
                <span className="eyebrow">PROMPT EN INGLÉS</span>
                <p className="al-dev-drawer__prompt">{active.promptInfo.englishPrompt}</p>
              </div>
              <div className="al-dev-drawer__meta">
                <Badge>{active.promptInfo.width}×{active.promptInfo.height}</Badge>
                <Badge tone={active.promptInfo.useNsfwLora ? 'gold' : 'sea'}>
                  LoRA NSFW: {active.promptInfo.useNsfwLora ? 'Sí' : 'No'}
                </Badge>
                <Badge>{active.promptInfo.references.length} ref(s)</Badge>
              </div>
              {active.promptInfo.references.length > 0 && (
                <div className="al-dev-drawer__refs">
                  {active.promptInfo.references.map((ref) => {
                    const thumbUrl = getImageUrl(ref.relativePath);
                    return (
                      <div key={`${ref.role}-${ref.entityId}`} className="al-dev-ref-chip">
                        {thumbUrl && <img src={thumbUrl} alt={ref.entityName} />}
                        <span>
                          {ref.entityName} ({ref.role})
                        </span>
                      </div>
                    );
                  })}
                </div>
              )}
            </div>
          )}
        </div>
      )}
    </div>
  );
}

export function TurnSceneGallery({
  images,
  readOnly,
  busy,
  comfyReachable,
  deletingImageId,
  onOpenLightbox,
  onRegenerate,
  onDelete,
}: {
  images: StoryImageDto[];
  readOnly: boolean;
  busy: boolean;
  comfyReachable: boolean;
  deletingImageId: string | null;
  onOpenLightbox: (img: StoryImageDto) => void;
  onRegenerate: () => void;
  onDelete: (img: StoryImageDto) => void;
}) {
  const [expandedDevIds, setExpandedDevIds] = useState<Record<string, boolean>>({});
  const [copiedId, setCopiedId] = useState<string | null>(null);

  const readyImages = images.filter((img) => img.status === 'Ready' && Boolean(img.filePath));
  if (readyImages.length === 0) return null;

  const toggleDev = (id: string) => {
    setExpandedDevIds((prev) => ({ ...prev, [id]: !prev[id] }));
  };

  const handleCopyPrompt = async (img: StoryImageDto) => {
    if (!img.prompt) return;
    try {
      await navigator.clipboard.writeText(img.prompt);
      setCopiedId(img.id);
      window.setTimeout(() => setCopiedId((curr) => (curr === img.id ? null : curr)), 1800);
    } catch {
      // Clipboard unavailable
    }
  };

  return (
    <div className={`al-scene-gallery ${readyImages.length > 1 ? 'al-scene-gallery--multi' : ''}`}>
      {readyImages.map((img) => {
        const imgUrl = getImageUrl(img.filePath);
        if (!imgUrl) return null;
        const devOpen = Boolean(expandedDevIds[img.id]);
        const durationLabel = formatDurationSec(img.durationMs);
        const isDeleting = deletingImageId === img.id;

        return (
          <figure key={img.id} className="al-scene-card">
            <button
              type="button"
              className="al-scene-card__media"
              onClick={() => onOpenLightbox(img)}
              title="Clic para ampliar la escena"
            >
              <img src={imgUrl} alt="Ilustración de escena generada" loading="lazy" />
              <span className="al-scene-card__zoom">
                <Maximize2 size={14} />
              </span>
            </button>

            <figcaption className="al-scene-card__bar">
              <div className="al-row" style={{ gap: 6, flexWrap: 'wrap' }}>
                {img.width && img.height && (
                  <span className="al-field__hint">
                    {img.width}×{img.height}
                  </span>
                )}
                {durationLabel && <span className="al-field__hint">· {durationLabel}</span>}
                {img.referenceImages.length > 0 && (
                  <span className="al-field__hint">· {img.referenceImages.length} ref(s)</span>
                )}
              </div>

              <div className="al-row" style={{ gap: 4, flexWrap: 'wrap' }}>
                <button
                  type="button"
                  className="al-btn al-btn--ghost al-btn--sm"
                  onClick={() => onOpenLightbox(img)}
                  title="Ver a pantalla completa"
                >
                  <Maximize2 size={13} />
                  Ampliar
                </button>
                {!readOnly && (
                  <button
                    type="button"
                    className="al-btn al-btn--ghost al-btn--sm"
                    onClick={onRegenerate}
                    disabled={busy || !comfyReachable}
                    title={
                      !comfyReachable
                        ? 'ComfyUI no está conectado.'
                        : 'Generar una nueva variación visual de esta escena'
                    }
                  >
                    <RefreshCw size={13} />
                    Regenerar
                  </button>
                )}
                <button
                  type="button"
                  className={`al-btn al-btn--ghost al-btn--sm ${devOpen ? 'is-active' : ''}`}
                  onClick={() => toggleDev(img.id)}
                  title="Mostrar u ocultar prompt y metadatos de generación (modo desarrollo)"
                >
                  <Code2 size={13} />
                  Dev
                  {devOpen ? <ChevronUp size={12} /> : <ChevronDown size={12} />}
                </button>
                {!readOnly && (
                  <button
                    type="button"
                    className="al-btn al-btn--ghost al-btn--sm"
                    onClick={() => onDelete(img)}
                    disabled={busy || isDeleting}
                    title="Eliminar esta ilustración"
                  >
                    {isDeleting ? <Loader2 size={13} className="al-spin" /> : <Trash2 size={13} />}
                  </button>
                )}
              </div>
            </figcaption>

            {devOpen && (
              <div className="al-dev-drawer">
                <div className="al-dev-drawer__section">
                  <div className="al-row-between">
                    <span className="eyebrow">PROMPT VISUAL (INGLÉS)</span>
                    {img.prompt && (
                      <button
                        type="button"
                        className="al-btn al-btn--ghost al-btn--sm"
                        onClick={() => void handleCopyPrompt(img)}
                      >
                        {copiedId === img.id ? <Check size={12} /> : <Copy size={12} />}
                        {copiedId === img.id ? 'Copiado' : 'Copiar'}
                      </button>
                    )}
                  </div>
                  <p className="al-dev-drawer__prompt">{img.prompt || '(sin prompt registrado)'}</p>
                </div>

                <div className="al-dev-drawer__meta">
                  {img.seed !== null && <Badge>Seed: {img.seed}</Badge>}
                  {img.workflowName && <Badge tone="aqua">{img.workflowName}</Badge>}
                  {img.width && img.height && (
                    <Badge>
                      {img.width}×{img.height}
                    </Badge>
                  )}
                  {durationLabel && <Badge tone="sea">Render: {durationLabel}</Badge>}
                  <Badge tone={img.useNsfwLora ? 'gold' : 'neutral'}>
                    LoRA NSFW: {img.useNsfwLora ? 'Sí' : 'No'}
                  </Badge>
                </div>

                <div className="al-dev-drawer__section">
                  <span className="eyebrow">REFERENCIAS USADAS ({img.referenceImages.length})</span>
                  {img.referenceImages.length === 0 ? (
                    <span className="al-field__hint">Sin imágenes de referencia (generación solo texto).</span>
                  ) : (
                    <div className="al-dev-drawer__refs">
                      {img.referenceImages.map((relPath) => {
                        const thumbUrl = getImageUrl(relPath);
                        const shortName = relPath.split('/').pop() ?? relPath;
                        return (
                          <div key={relPath} className="al-dev-ref-chip" title={relPath}>
                            {thumbUrl && <img src={thumbUrl} alt={shortName} />}
                            <span>{shortName}</span>
                          </div>
                        );
                      })}
                    </div>
                  )}
                </div>
              </div>
            )}
          </figure>
        );
      })}
    </div>
  );
}

export function SceneImageLightbox({
  image,
  turnLabel,
  onClose,
}: {
  image: StoryImageDto | null;
  turnLabel: string;
  onClose: () => void;
}) {
  useEffect(() => {
    if (!image) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [image, onClose]);

  if (!image) return null;
  const imgUrl = getImageUrl(image.filePath);
  if (!imgUrl) return null;

  const durationLabel = formatDurationSec(image.durationMs);

  return (
    <div
      className="al-lightbox-backdrop"
      role="dialog"
      aria-modal="true"
      aria-label={`Ilustración de ${turnLabel}`}
      onMouseDown={(e) => {
        if (e.target === e.currentTarget) onClose();
      }}
    >
      <div className="al-lightbox">
        <div className="al-lightbox__header">
          <div className="al-row" style={{ gap: 8, flexWrap: 'wrap' }}>
            <span className="eyebrow" style={{ color: 'rgba(255,255,255,0.82)' }}>
              {turnLabel}
            </span>
            {image.width && image.height && (
              <Badge tone="aqua">
                {image.width}×{image.height}
              </Badge>
            )}
            {image.seed !== null && <Badge>Seed {image.seed}</Badge>}
            {durationLabel && <Badge tone="sea">{durationLabel}</Badge>}
          </div>
          <div className="al-row" style={{ gap: 8 }}>
            <a
              href={imgUrl}
              target="_blank"
              rel="noreferrer"
              className="al-btn al-btn--outline al-btn--sm"
              style={{ background: 'rgba(255,255,255,0.92)' }}
            >
              <ExternalLink size={13} />
              Abrir original
            </a>
            <button
              type="button"
              className="al-btn al-btn--outline al-btn--sm"
              style={{ background: 'rgba(255,255,255,0.92)' }}
              onClick={onClose}
              aria-label="Cerrar visor"
            >
              <X size={15} />
            </button>
          </div>
        </div>

        <div className="al-lightbox__stage">
          <img src={imgUrl} alt={`Ilustración de ${turnLabel}`} />
        </div>
      </div>
    </div>
  );
}
