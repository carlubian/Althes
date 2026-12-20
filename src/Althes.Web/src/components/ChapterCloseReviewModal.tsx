import { useEffect, useState } from 'react';
import {
  AlertTriangle,
  Check,
  CheckCircle2,
  EyeOff,
  Loader2,
  Lock,
  RefreshCw,
  Sparkles,
  X,
} from 'lucide-react';
import { api } from '../api/client';
import type {
  ChapterCloseReviewDto,
  CommitCloseChapterResponse,
  ConflictResolutionStatus,
  ReviewChangeDecisionRequest,
  ReviewConflictDecisionRequest,
  ReviewStatus,
} from '../api/types';
import { Badge, Dialog, useToast } from './ui';

interface ChangeDraftState {
  decision: ReviewStatus;
  editedText: string;
  isSecret: boolean;
}

interface ConflictDraftState {
  resolution: ConflictResolutionStatus;
  replacementText: string;
  isSecret: boolean;
}

interface ChapterCloseReviewModalProps {
  open: boolean;
  storyId: string;
  chapterNumber: number;
  chapterTitle: string;
  hasPendingDraft: boolean;
  onClose: () => void;
  onCommitted: (result: CommitCloseChapterResponse) => void;
}

export function ChapterCloseReviewModal({
  open,
  storyId,
  chapterNumber,
  chapterTitle,
  hasPendingDraft,
  onClose,
  onCommitted,
}: ChapterCloseReviewModalProps) {
  const { notify } = useToast();

  const [step, setStep] = useState<'launch' | 'preparing' | 'review'>('launch');
  const [generateClosingScene, setGenerateClosingScene] = useState(false);
  const [runSemanticCheck, setRunSemanticCheck] = useState(true);
  const [statusMessage, setStatusMessage] = useState('Preparando análisis del capítulo...');
  const [closingPreview, setClosingPreview] = useState('');

  const [review, setReview] = useState<ChapterCloseReviewDto | null>(null);
  const [summaryText, setSummaryText] = useState('');
  const [changeStates, setChangeStates] = useState<Record<string, ChangeDraftState>>({});
  const [conflictStates, setConflictStates] = useState<Record<string, ConflictDraftState>>({});
  const [committing, setCommitting] = useState(false);

  const hydrateReview = (dto: ChapterCloseReviewDto) => {
    setReview(dto);
    setSummaryText(dto.chapterSummary);

    const nextChanges: Record<string, ChangeDraftState> = {};
    for (const ch of dto.visibleChanges) {
      nextChanges[ch.id] = {
        decision: 'Accepted',
        editedText: ch.displayText,
        isSecret: ch.isSecret,
      };
    }
    setChangeStates(nextChanges);

    const nextConflicts: Record<string, ConflictDraftState> = {};
    for (const conf of dto.visibleConflicts) {
      nextConflicts[conf.id] = {
        resolution: 'Open',
        replacementText: conf.proposedText,
        isSecret: false,
      };
    }
    setConflictStates(nextConflicts);
    setStep('review');
  };

  useEffect(() => {
    if (!open) return;
    setClosingPreview('');
    setCommitting(false);

    if (hasPendingDraft) {
      setStep('preparing');
      setStatusMessage('Cargando revisión pendiente...');
      api
        .getPendingCloseReview(storyId)
        .then(hydrateReview)
        .catch(() => {
          setStep('launch');
        });
    } else {
      setReview(null);
      setStep('launch');
    }
  }, [open, storyId, hasPendingDraft]);

  const startPrepare = async () => {
    setStep('preparing');
    setClosingPreview('');
    setStatusMessage(
      generateClosingScene
        ? 'Generando escena de cierre del capítulo...'
        : 'Extrayendo hechos, eventos y cambios del capítulo...',
    );

    let receivedReview = false;
    try {
      await api.prepareCloseChapterStream(
        storyId,
        {
          generateClosingScene,
          runSemanticContradictionCheck: runSemanticCheck,
        },
        {
          onStatus: (msg) => setStatusMessage(msg),
          onToken: (delta) => setClosingPreview((prev) => prev + delta),
          onReview: (dto) => {
            receivedReview = true;
            hydrateReview(dto);
          },
          onError: (msg) => {
            notify(msg, 'error');
            setStep('launch');
          },
        },
      );
      if (!receivedReview) {
        setStep('launch');
      }
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo preparar el cierre del capítulo.', 'error');
      setStep('launch');
    }
  };

  const unresolvedConflictCount = review
    ? review.visibleConflicts.filter((c) => (conflictStates[c.id]?.resolution ?? 'Open') === 'Open').length
    : 0;

  const handleCommit = async () => {
    if (!review) return;
    if (unresolvedConflictCount > 0) {
      notify('Resuelve todas las contradicciones visibles antes de cerrar el capítulo.', 'error');
      return;
    }

    setCommitting(true);
    try {
      const changeDecisions: ReviewChangeDecisionRequest[] = review.visibleChanges.map((ch) => {
        const st = changeStates[ch.id];
        if (!st) return { changeId: ch.id, decision: 'Accepted' };
        if (st.decision === 'Rejected') return { changeId: ch.id, decision: 'Rejected' };

        const textChanged = ch.supportsTextEdit && st.editedText.trim() !== ch.displayText.trim();
        const secretChanged = ch.supportsSecretToggle && st.isSecret !== ch.isSecret;
        return {
          changeId: ch.id,
          decision: textChanged || secretChanged ? 'Edited' : 'Accepted',
          editedText: textChanged ? st.editedText.trim() : undefined,
          isSecret: secretChanged ? st.isSecret : undefined,
        };
      });

      const conflictDecisions: ReviewConflictDecisionRequest[] = review.visibleConflicts.map((c) => {
        const st = conflictStates[c.id];
        return {
          conflictId: c.id,
          resolution: st.resolution,
          replacementText: st.resolution === 'AcceptProposed' ? st.replacementText.trim() : undefined,
          isSecret: st.resolution === 'AcceptProposed' ? st.isSecret : undefined,
        };
      });

      const result = await api.commitCloseChapter(storyId, {
        chapterSummary: summaryText.trim() || review.chapterSummary,
        changeDecisions,
        conflictDecisions,
      });

      notify(`Capítulo ${chapterNumber} cerrado y memoria guardada.`, 'success');
      onCommitted(result);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo cerrar el capítulo.', 'error');
    } finally {
      setCommitting(false);
    }
  };

  return (
    <Dialog
      open={open}
      onClose={step === 'preparing' || committing ? () => {} : onClose}
      title={`Cerrar capítulo ${chapterNumber}${chapterTitle ? `: ${chapterTitle}` : ''}`}
      eyebrow="REVISIÓN DE FIN DE CAPÍTULO"
      wide
      footer={
        step === 'launch' ? (
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={onClose}>
              Cancelar
            </button>
            <button type="button" className="al-btn al-btn--primary" onClick={startPrepare}>
              <Sparkles size={15} />
              Analizar y preparar cierre
            </button>
          </>
        ) : step === 'review' ? (
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={onClose} disabled={committing}>
              Cancelar y seguir jugando
            </button>
            <button
              type="button"
              className="al-btn al-btn--primary"
              onClick={handleCommit}
              disabled={committing || unresolvedConflictCount > 0}
              title={
                unresolvedConflictCount > 0
                  ? `Faltan ${unresolvedConflictCount} contradicción(es) visible(s) por resolver.`
                  : 'Acepta los cambios seleccionados y cierra el capítulo.'
              }
            >
              {committing ? <Loader2 size={15} className="al-spin" /> : <CheckCircle2 size={15} />}
              {committing
                ? 'Guardando memoria...'
                : unresolvedConflictCount > 0
                  ? `Resuelve ${unresolvedConflictCount} contradicción(es)`
                  : 'Aceptar todo y cerrar capítulo'}
            </button>
          </>
        ) : undefined
      }
    >
      {step === 'launch' && (
        <div className="al-stack">
          <p style={{ fontSize: 'var(--text-base)', color: 'var(--text-secondary)', lineHeight: 1.6 }}>
            Al cerrar el capítulo, el motor extraerá el resumen, los hechos duraderos, eventos y cambios de personajes o
            lugares para preparar la memoria del siguiente capítulo. Podrás aceptar todo con un clic o revisar cada
            cambio visible.
          </p>

          <label className="al-switch-row" style={{ cursor: 'pointer' }}>
            <div>
              <div className="al-field__label">Generar breve escena de cierre</div>
              <div className="al-field__hint">
                El narrador redactará un último párrafo atmosférico antes de extraer la memoria.
              </div>
            </div>
            <input
              type="checkbox"
              checked={generateClosingScene}
              onChange={(e) => setGenerateClosingScene(e.target.checked)}
            />
          </label>

          <label className="al-switch-row" style={{ cursor: 'pointer' }}>
            <div>
              <div className="al-field__label">Comprobación semántica de contradicciones</div>
              <div className="al-field__hint">
                Compara los nuevos hechos con la memoria previa para avisarte si hay alguna contradicción visible.
              </div>
            </div>
            <input
              type="checkbox"
              checked={runSemanticCheck}
              onChange={(e) => setRunSemanticCheck(e.target.checked)}
            />
          </label>
        </div>
      )}

      {step === 'preparing' && (
        <div className="al-stack" style={{ padding: 'var(--space-4) 0' }}>
          <div className="al-row" style={{ gap: 12 }}>
            <Loader2 size={22} className="al-spin" color="var(--accent)" />
            <div>
              <div className="al-field__label">{statusMessage}</div>
              <div className="al-field__hint">
                Esto usa el modelo local y puede tardar unos segundos según la longitud del capítulo.
              </div>
            </div>
          </div>

          {closingPreview && (
            <div className="al-card al-card--solid" style={{ padding: 'var(--space-4)' }}>
              <div className="eyebrow" style={{ marginBottom: 6 }}>
                ESCENA DE CIERRE
              </div>
              <p style={{ whiteSpace: 'pre-wrap', lineHeight: 1.65 }}>{closingPreview}</p>
            </div>
          )}
        </div>
      )}

      {step === 'review' && review && (
        <div className="al-stack">
          {(review.hiddenChangeCount > 0 || review.hiddenConflictCount > 0) && (
            <div className="al-spoiler-banner">
              <EyeOff size={18} style={{ flex: 'none', marginTop: 2 }} />
              <div style={{ fontSize: 'var(--text-sm)' }}>
                <strong>Memoria interna protegida sin spoilers:</strong> hay{' '}
                <strong>{review.hiddenChangeCount}</strong> cambio(s) interno(s) (secretos u objetivos)
                {review.hiddenConflictCount > 0 && (
                  <>
                    {' '}
                    y <strong>{review.hiddenConflictCount}</strong> conflicto(s) oculto(s)
                  </>
                )}{' '}
                que se aplicarán o quedarán registrados automáticamente. Si deseas inspeccionarlos más tarde, entra en{' '}
                <em>Gestionar historia</em>.
              </div>
            </div>
          )}

          <div className="al-field">
            <label className="al-field__label" htmlFor="al-chapter-summary">
              Resumen del capítulo
            </label>
            <textarea
              id="al-chapter-summary"
              className="al-textarea"
              rows={3}
              value={summaryText}
              onChange={(e) => setSummaryText(e.target.value)}
            />
          </div>

          {review.visibleConflicts.length > 0 && (
            <div className="al-stack" style={{ gap: 10 }}>
              <div className="al-row-between">
                <div className="al-row">
                  <AlertTriangle size={17} color="var(--coral-600)" />
                  <span className="al-field__label">
                    Contradicciones visibles ({review.visibleConflicts.length}) — resolución obligatoria
                  </span>
                </div>
                <Badge tone={unresolvedConflictCount > 0 ? 'danger' : 'sea'}>
                  {unresolvedConflictCount > 0
                    ? `${unresolvedConflictCount} pendiente(s)`
                    : 'Todas resueltas'}
                </Badge>
              </div>

              {review.visibleConflicts.map((conf) => {
                const st = conflictStates[conf.id] ?? {
                  resolution: 'Open' as ConflictResolutionStatus,
                  replacementText: conf.proposedText,
                  isSecret: false,
                };
                return (
                  <div key={conf.id} className="al-review-item al-review-item--conflict">
                    <div className="al-row-between" style={{ gap: 8 }}>
                      <Badge tone="danger">Contradicción</Badge>
                      {st.resolution !== 'Open' && (
                        <Badge tone="sea">
                          {st.resolution === 'AcceptProposed'
                            ? 'Reemplazará hecho anterior'
                            : st.resolution === 'KeepExisting'
                              ? 'Mantendrá hecho anterior'
                              : 'Descartada'}
                        </Badge>
                      )}
                    </div>

                    <div className="al-review-diff">
                      <div>
                        <span className="eyebrow">HECHO ANTERIOR</span>
                        <p>{conf.existingFactText}</p>
                      </div>
                      <div>
                        <span className="eyebrow">PROPUESTO EN ESTE CAPÍTULO</span>
                        <p>{conf.proposedText}</p>
                      </div>
                    </div>

                    {conf.conflictReason && (
                      <div className="al-field__hint">Motivo: {conf.conflictReason}</div>
                    )}

                    <div className="al-row" style={{ gap: 8, flexWrap: 'wrap' }}>
                      <button
                        type="button"
                        className={`al-btn al-btn--sm ${
                          st.resolution === 'AcceptProposed' ? 'al-btn--primary' : 'al-btn--outline'
                        }`}
                        onClick={() =>
                          setConflictStates((prev) => ({
                            ...prev,
                            [conf.id]: { ...st, resolution: 'AcceptProposed' },
                          }))
                        }
                      >
                        <RefreshCw size={13} />
                        Aceptar y reemplazar hecho anterior
                      </button>
                      <button
                        type="button"
                        className={`al-btn al-btn--sm ${
                          st.resolution === 'KeepExisting' ? 'al-btn--secondary' : 'al-btn--outline'
                        }`}
                        onClick={() =>
                          setConflictStates((prev) => ({
                            ...prev,
                            [conf.id]: { ...st, resolution: 'KeepExisting' },
                          }))
                        }
                      >
                        <Check size={13} />
                        Mantener hecho anterior
                      </button>
                      <button
                        type="button"
                        className={`al-btn al-btn--sm ${
                          st.resolution === 'Dismissed' ? 'al-btn--secondary' : 'al-btn--ghost'
                        }`}
                        onClick={() =>
                          setConflictStates((prev) => ({
                            ...prev,
                            [conf.id]: { ...st, resolution: 'Dismissed' },
                          }))
                        }
                      >
                        <X size={13} />
                        Descartar
                      </button>
                    </div>

                    {st.resolution === 'AcceptProposed' && (
                      <div className="al-stack" style={{ gap: 8, marginTop: 4 }}>
                        <input
                          type="text"
                          className="al-input"
                          value={st.replacementText}
                          onChange={(e) =>
                            setConflictStates((prev) => ({
                              ...prev,
                              [conf.id]: { ...st, replacementText: e.target.value },
                            }))
                          }
                          placeholder="Texto final del hecho de reemplazo"
                        />
                        <label className="al-row" style={{ fontSize: 'var(--text-xs)', cursor: 'pointer' }}>
                          <input
                            type="checkbox"
                            checked={st.isSecret}
                            onChange={(e) =>
                              setConflictStates((prev) => ({
                                ...prev,
                                [conf.id]: { ...st, isSecret: e.target.checked },
                              }))
                            }
                          />
                          <Lock size={12} />
                          <span>Marcar el nuevo hecho como secreto del narrador</span>
                        </label>
                      </div>
                    )}
                  </div>
                );
              })}
            </div>
          )}

          <div className="al-stack" style={{ gap: 10 }}>
            <div className="al-row-between" style={{ gap: 8, flexWrap: 'wrap' }}>
              <span className="al-field__label">
                Cambios visibles propuestos ({review.visibleChanges.length})
              </span>
              <span className="al-field__hint">
                Todos están aceptados por defecto; edita o rechaza solo lo que quieras corregir.
              </span>
            </div>

            {review.visibleChanges.length === 0 ? (
              <div className="al-switch-row">
                <span className="al-field__hint">
                  No se propusieron cambios visibles nuevos en este capítulo.
                </span>
              </div>
            ) : (
              review.visibleChanges.map((ch) => {
                const st = changeStates[ch.id] ?? {
                  decision: 'Accepted' as ReviewStatus,
                  editedText: ch.displayText,
                  isSecret: ch.isSecret,
                };
                const isRejected = st.decision === 'Rejected';
                return (
                  <div
                    key={ch.id}
                    className={`al-review-item ${isRejected ? 'is-rejected' : ''}`}
                  >
                    <div className="al-row-between" style={{ gap: 8 }}>
                      <div className="al-row" style={{ gap: 6, flexWrap: 'wrap' }}>
                        <Badge tone={isRejected ? 'neutral' : 'aqua'}>{ch.typeLabel}</Badge>
                        {ch.category && <Badge>{ch.category}</Badge>}
                        {ch.importance && <Badge tone="azure">{ch.importance}</Badge>}
                        {ch.sourceTurnNumber > 0 && <Badge>Turno {ch.sourceTurnNumber}</Badge>}
                      </div>
                      <button
                        type="button"
                        className={`al-btn al-btn--sm ${isRejected ? 'al-btn--outline' : 'al-btn--ghost'}`}
                        onClick={() =>
                          setChangeStates((prev) => ({
                            ...prev,
                            [ch.id]: {
                              ...st,
                              decision: isRejected ? 'Accepted' : 'Rejected',
                            },
                          }))
                        }
                      >
                        {isRejected ? (
                          <>
                            <Check size={13} /> Restaurar
                          </>
                        ) : (
                          <>
                            <X size={13} /> Rechazar
                          </>
                        )}
                      </button>
                    </div>

                    {ch.secondaryText && (
                      <div className="al-field__hint" style={{ fontWeight: 600 }}>
                        {ch.secondaryText}
                      </div>
                    )}

                    {ch.supportsTextEdit && !isRejected ? (
                      <textarea
                        rows={2}
                        className="al-textarea"
                        value={st.editedText}
                        onChange={(e) =>
                          setChangeStates((prev) => ({
                            ...prev,
                            [ch.id]: { ...st, editedText: e.target.value },
                          }))
                        }
                      />
                    ) : (
                      <div
                        style={{
                          fontSize: 'var(--text-sm)',
                          textDecoration: isRejected ? 'line-through' : 'none',
                          color: isRejected ? 'var(--text-muted)' : 'var(--text-primary)',
                        }}
                      >
                        {st.editedText}
                      </div>
                    )}

                    {ch.supportsSecretToggle && !isRejected && (
                      <label className="al-row" style={{ fontSize: 'var(--text-xs)', cursor: 'pointer' }}>
                        <input
                          type="checkbox"
                          checked={st.isSecret}
                          onChange={(e) =>
                            setChangeStates((prev) => ({
                              ...prev,
                              [ch.id]: { ...st, isSecret: e.target.checked },
                            }))
                          }
                        />
                        <Lock size={12} />
                        <span>Guardar como secreto del narrador (solo visible en Gestionar historia)</span>
                      </label>
                    )}
                  </div>
                );
              })
            )}
          </div>
        </div>
      )}
    </Dialog>
  );
}
