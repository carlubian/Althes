import { useContext, useEffect, useMemo, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { BookOpen, Copy, Eye, Plus, Search, ShieldAlert, Sparkles, Star, Trash2, Wand2 } from 'lucide-react';
import { api } from '../api/client';
import type { CharacterDto, GoalStatus, LocationDto, StorySummaryDto } from '../api/types';
import { ShellContext } from '../components/AppShell';
import { Badge, Dialog, EmptyState, SwitchField, useToast } from '../components/ui';

interface DraftGoal {
  text: string;
  rationale?: string;
  status: GoalStatus;
}

export function StoriesPage() {
  const { refreshHealth } = useContext(ShellContext);
  const { notify } = useToast();
  const navigate = useNavigate();

  const [stories, setStories] = useState<StorySummaryDto[]>([]);
  const [characters, setCharacters] = useState<CharacterDto[]>([]);
  const [locations, setLocations] = useState<LocationDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [query, setQuery] = useState('');

  // Create wizard state
  const [createOpen, setCreateOpen] = useState(false);
  const [step, setStep] = useState<1 | 2 | 3>(1);
  const [title, setTitle] = useState('');
  const [premise, setPremise] = useState('');
  const [tone, setTone] = useState('');
  const [language, setLanguage] = useState('es');
  const [visualStyle, setVisualStyle] = useState('');
  const [narratorRules, setNarratorRules] = useState('');
  const [contentLimits, setContentLimits] = useState('');
  const [protagonistId, setProtagonistId] = useState('');
  const [selectedNpcIds, setSelectedNpcIds] = useState<string[]>([]);
  const [selectedLocIds, setSelectedLocIds] = useState<string[]>([]);
  const [discoveredLocIds, setDiscoveredLocIds] = useState<string[]>([]);
  const [draftGoals, setDraftGoals] = useState<DraftGoal[]>([]);
  const [newGoalText, setNewGoalText] = useState('');
  const [generatingGoals, setGeneratingGoals] = useState(false);
  const [creating, setCreating] = useState(false);

  // Duplicate story dialog state
  const [dupSource, setDupSource] = useState<StorySummaryDto | null>(null);
  const [dupTitle, setDupTitle] = useState('');
  const [dupPremise, setDupPremise] = useState('');
  const [dupTone, setDupTone] = useState('');
  const [dupLanguage, setDupLanguage] = useState('es');
  const [dupVisualStyle, setDupVisualStyle] = useState('');
  const [dupRules, setDupRules] = useState('');
  const [dupLimits, setDupLimits] = useState('');
  const [dupCopyGoals, setDupCopyGoals] = useState(true);
  const [duplicating, setDuplicating] = useState(false);

  const load = async () => {
    setLoading(true);
    try {
      const [s, c, l] = await Promise.all([api.listStories(), api.listCharacters(), api.listLocations()]);
      setStories(s);
      setCharacters(c);
      setLocations(l);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudieron cargar las historias.', 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void load();
  }, []);

  const protagonists = useMemo(() => characters.filter((c) => c.isProtagonist), [characters]);
  const npcs = useMemo(() => characters.filter((c) => !c.isProtagonist), [characters]);

  const visible = useMemo(() => {
    if (!query.trim()) return stories;
    const q = query.trim().toLowerCase();
    return stories.filter((s) =>
      `${s.title} ${s.premise} ${s.tone} ${s.protagonistName ?? ''}`.toLowerCase().includes(q),
    );
  }, [stories, query]);

  const openCreate = () => {
    setStep(1);
    setTitle('');
    setPremise('');
    setTone('');
    setLanguage('es');
    setVisualStyle('');
    setNarratorRules('');
    setContentLimits('');
    setProtagonistId(protagonists[0]?.id ?? '');
    setSelectedNpcIds([]);
    setSelectedLocIds([]);
    setDiscoveredLocIds([]);
    setDraftGoals([]);
    setNewGoalText('');
    setCreateOpen(true);
  };

  const toggleLocation = (id: string) => {
    if (selectedLocIds.includes(id)) {
      setSelectedLocIds((prev) => prev.filter((x) => x !== id));
      setDiscoveredLocIds((prev) => prev.filter((x) => x !== id));
    } else {
      setSelectedLocIds((prev) => [...prev, id]);
    }
  };

  const openDuplicate = async (s: StorySummaryDto) => {
    setDupSource(s);
    setDupTitle(`${s.title} (copia)`);
    setDupPremise(s.premise);
    setDupTone(s.tone);
    setDupLanguage(s.language);
    setDupVisualStyle(s.visualStyle);
    setDupRules('');
    setDupLimits('');
    setDupCopyGoals(true);
    try {
      const overview = await api.getStoryOverview(s.id);
      setDupRules(overview.story.narratorRules);
      setDupLimits(overview.story.contentLimits);
    } catch {
      // keep summary fields if overview fails
    }
  };

  const handleDuplicate = async () => {
    if (!dupSource) return;
    if (!dupTitle.trim()) {
      notify('El título es obligatorio.', 'gold');
      return;
    }
    setDuplicating(true);
    try {
      const created = await api.duplicateStory(dupSource.id, {
        title: dupTitle.trim(),
        premise: dupPremise,
        tone: dupTone,
        language: dupLanguage,
        visualStyle: dupVisualStyle,
        narratorRules: dupRules,
        contentLimits: dupLimits,
        copyGoals: dupCopyGoals,
      });
      notify(`Historia duplicada desde cero como «${created.title}».`, 'success');
      setDupSource(null);
      await refreshHealth();
      navigate(`/stories/${created.id}`);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo duplicar la historia.', 'error');
    } finally {
      setDuplicating(false);
    }
  };

  const toggleId = (list: string[], id: string, setter: (v: string[]) => void) => {
    setter(list.includes(id) ? list.filter((x) => x !== id) : [...list, id]);
  };

  const handleGenerateGoals = async () => {
    if (!premise.trim()) {
      notify('Escribe una premisa en el paso 1 antes de pedir objetivos al narrador.', 'gold');
      return;
    }
    setGeneratingGoals(true);
    try {
      const res = await api.generateDraftGoals({
        title: title.trim() || 'Historia sin título',
        premise: premise.trim(),
        tone: tone.trim(),
        language,
        narratorRules: narratorRules.trim(),
        protagonistCharacterId: protagonistId || undefined,
        npcCharacterIds: selectedNpcIds,
        locationIds: selectedLocIds,
        count: 4,
      });
      if (res.goals.length === 0) {
        notify('El modelo no devolvió objetivos válidos. Puedes añadirlos manualmente.', 'gold');
      } else {
        setDraftGoals(res.goals.map((g) => ({ text: g.text, rationale: g.rationale, status: 'Active' })));
        notify(`${res.goals.length} objetivos propuestos con ${res.model}.`, 'success');
      }
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudieron generar objetivos con IA.', 'gold');
    } finally {
      setGeneratingGoals(false);
    }
  };

  const addManualGoal = () => {
    if (!newGoalText.trim()) return;
    setDraftGoals((prev) => [...prev, { text: newGoalText.trim(), status: 'Active' }]);
    setNewGoalText('');
  };

  const handleCreate = async () => {
    if (!title.trim()) {
      notify('El título es obligatorio.', 'gold');
      setStep(1);
      return;
    }
    if (!protagonistId) {
      notify('Selecciona un protagonista de la biblioteca.', 'gold');
      setStep(2);
      return;
    }

    setCreating(true);
    try {
      const created = await api.createStory({
        title: title.trim(),
        premise: premise.trim(),
        tone: tone.trim(),
        language,
        visualStyle: visualStyle.trim(),
        narratorRules: narratorRules.trim(),
        contentLimits: contentLimits.trim(),
        protagonistCharacterId: protagonistId,
        npcCharacterIds: selectedNpcIds,
        locationIds: selectedLocIds,
        discoveredLocationIds: discoveredLocIds.filter((id) => selectedLocIds.includes(id)),
        initialGoals: draftGoals
          .filter((g) => g.text.trim())
          .map((g) => ({ text: g.text.trim(), status: g.status })),
      });
      notify(`Historia «${created.title}» creada.`, 'success');
      setCreateOpen(false);
      await refreshHealth();
      navigate(`/stories/${created.id}`);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo crear la historia.', 'error');
    } finally {
      setCreating(false);
    }
  };

  const handleDelete = async (s: StorySummaryDto) => {
    if (!window.confirm(`¿Eliminar la historia «${s.title}» y todo su estado (hechos, objetivos y capítulos)?`)) return;
    try {
      await api.deleteStory(s.id);
      notify(`Historia «${s.title}» eliminada.`, 'info');
      await load();
      await refreshHealth();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo eliminar.', 'error');
    }
  };

  return (
    <>
      <div className="al-toolbar">
        <div className="al-search-wrap">
          <Search size={16} />
          <input
            className="al-input"
            placeholder="Buscar historia por título, tono o premisa..."
            value={query}
            onChange={(e) => setQuery(e.target.value)}
          />
        </div>
        <button type="button" className="al-btn al-btn--primary" onClick={openCreate}>
          <Plus size={16} />
          Nueva historia
        </button>
      </div>

      {loading ? (
        <div className="al-card al-card--solid">Cargando historias...</div>
      ) : visible.length === 0 ? (
        <EmptyState
          icon={<BookOpen size={38} />}
          title="Todavía no has creado ninguna historia"
          description="Cada historia copia su protagonista, reparto y lugares desde la biblioteca para evolucionar de forma independiente."
          action={
            <button type="button" className="al-btn al-btn--primary" onClick={openCreate}>
              <Plus size={16} />
              Crear primera historia
            </button>
          }
        />
      ) : (
        <div className="al-grid">
          {visible.map((s) => (
            <article key={s.id} className="al-card al-card--interactive">
              <div className="al-card__header">
                <div>
                  <h3 className="al-card__title">{s.title}</h3>
                  <div className="al-card__sub">
                    {s.protagonistName ? `Protagonista: ${s.protagonistName}` : 'Sin protagonista'}
                  </div>
                </div>
                <div className="al-row" style={{ gap: 4 }}>
                  <button
                    type="button"
                    className="al-icon-btn"
                    onClick={() => openDuplicate(s)}
                    title="Duplicar desde cero (capítulo 1)"
                  >
                    <Copy size={15} />
                  </button>
                  <button
                    type="button"
                    className="al-icon-btn al-icon-btn--danger"
                    onClick={() => handleDelete(s)}
                    title="Eliminar historia"
                  >
                    <Trash2 size={15} />
                  </button>
                </div>
              </div>

              <p className="al-clamp-2" style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                {s.premise || 'Sin premisa.'}
              </p>

              <div className="al-row" style={{ gap: 6 }}>
                <Badge tone="aqua">{s.language.toUpperCase()}</Badge>
                {s.tone && <Badge tone="azure">{s.tone}</Badge>}
                {s.visualStyle && <Badge tone="gold">{s.visualStyle}</Badge>}
                <Badge>{s.castCount} reparto</Badge>
                <Badge>{s.chapterCount} cap.</Badge>
              </div>

              <div className="al-card__footer">
                <Link to={`/stories/${s.id}`} className="al-btn al-btn--outline al-btn--sm">
                  Abrir resumen
                </Link>
                <Link to={`/stories/${s.id}/manage`} className="al-btn al-btn--ghost al-btn--sm">
                  <ShieldAlert size={14} />
                  Gestionar
                </Link>
              </div>
            </article>
          ))}
        </div>
      )}

      <Dialog
        open={createOpen}
        wide
        eyebrow={`NUEVA HISTORIA · PASO ${step} DE 3`}
        title={
          step === 1
            ? 'Identidad, premisa y reglas'
            : step === 2
              ? 'Protagonista, reparto y localizaciones'
              : 'Objetivos iniciales del narrador'
        }
        onClose={() => setCreateOpen(false)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setCreateOpen(false)}>
              Cancelar
            </button>
            {step > 1 && (
              <button
                type="button"
                className="al-btn al-btn--outline"
                onClick={() => setStep((s) => (s === 3 ? 2 : 1))}
              >
                Anterior
              </button>
            )}
            {step < 3 ? (
              <button
                type="button"
                className="al-btn al-btn--primary"
                onClick={() => setStep((s) => (s === 1 ? 2 : 3))}
              >
                Siguiente
              </button>
            ) : (
              <button type="button" className="al-btn al-btn--primary" onClick={handleCreate} disabled={creating}>
                {creating ? 'Creando...' : 'Crear historia'}
              </button>
            )}
          </>
        }
      >
        <div className="al-tabs">
          <button type="button" className={`al-tab ${step === 1 ? 'is-active' : ''}`} onClick={() => setStep(1)}>
            1. Premisa y estilo
          </button>
          <button type="button" className={`al-tab ${step === 2 ? 'is-active' : ''}`} onClick={() => setStep(2)}>
            2. Reparto y lugares
          </button>
          <button type="button" className={`al-tab ${step === 3 ? 'is-active' : ''}`} onClick={() => setStep(3)}>
            3. Objetivos ({draftGoals.length})
          </button>
        </div>

        {step === 1 && (
          <div className="al-stack">
            <div className="al-grid--two">
              <div className="al-field">
                <label className="al-field__label">Título</label>
                <input
                  className="al-input"
                  placeholder="Ej. El cuaderno de mareas"
                  value={title}
                  onChange={(e) => setTitle(e.target.value)}
                />
              </div>
              <div className="al-field">
                <label className="al-field__label">Idioma narrativo</label>
                <select className="al-select" value={language} onChange={(e) => setLanguage(e.target.value)}>
                  <option value="es">Español (es)</option>
                  <option value="en">Inglés (en)</option>
                </select>
              </div>
            </div>

            <div className="al-field">
              <label className="al-field__label">Premisa</label>
              <textarea
                className="al-textarea"
                rows={3}
                placeholder="Situación de partida, conflicto central y gancho de la historia."
                value={premise}
                onChange={(e) => setPremise(e.target.value)}
              />
            </div>

            <div className="al-grid--two">
              <div className="al-field">
                <label className="al-field__label">Tono</label>
                <input
                  className="al-input"
                  placeholder="Ej. Misterio costero pausado, intriga política..."
                  value={tone}
                  onChange={(e) => setTone(e.target.value)}
                />
              </div>
              <div className="al-field">
                <label className="al-field__label">Estilo visual (hook M2)</label>
                <input
                  className="al-input"
                  placeholder="Ej. Acuarela luminosa, cine clásico 35mm..."
                  value={visualStyle}
                  onChange={(e) => setVisualStyle(e.target.value)}
                />
              </div>
            </div>

            <div className="al-grid--two">
              <div className="al-field">
                <label className="al-field__label">Reglas del narrador</label>
                <textarea
                  className="al-textarea"
                  rows={2}
                  placeholder="Instrucciones estilísticas o de ritmo para el narrador."
                  value={narratorRules}
                  onChange={(e) => setNarratorRules(e.target.value)}
                />
              </div>
              <div className="al-field">
                <label className="al-field__label">Límites de contenido</label>
                <textarea
                  className="al-textarea"
                  rows={2}
                  placeholder="Temas a evitar o matices de tono."
                  value={contentLimits}
                  onChange={(e) => setContentLimits(e.target.value)}
                />
              </div>
            </div>
          </div>
        )}

        {step === 2 && (
          <div className="al-stack">
            <div className="al-field">
              <label className="al-field__label">Protagonista (obligatorio)</label>
              <span className="al-field__hint">
                Solo aparecen personajes de biblioteca marcados como protagonista. Se copiará de forma aislada a esta
                historia.
              </span>
              {protagonists.length === 0 ? (
                <div className="al-banner">
                  <div className="al-banner__left">
                    <Star size={18} color="var(--gold-600)" />
                    <span style={{ fontSize: 'var(--text-sm)' }}>
                      No hay protagonistas en tu biblioteca. Crea uno primero en Personajes.
                    </span>
                  </div>
                  <Link to="/library/characters" className="al-btn al-btn--secondary al-btn--sm">
                    Ir a Personajes
                  </Link>
                </div>
              ) : (
                <select
                  className="al-select"
                  value={protagonistId}
                  onChange={(e) => setProtagonistId(e.target.value)}
                >
                  <option value="">Selecciona un protagonista...</option>
                  {protagonists.map((p) => (
                    <option key={p.id} value={p.id}>
                      {p.name} {p.shortDescription ? `— ${p.shortDescription.slice(0, 60)}` : ''}
                    </option>
                  ))}
                </select>
              )}
            </div>

            <div className="al-field">
              <label className="al-field__label">NPCs iniciales ({selectedNpcIds.length} seleccionados)</label>
              <span className="al-field__hint">
                Opcional. Entrarán en el reparto como «No introducido» hasta que aparezcan de forma orgánica.
              </span>
              <div className="al-row" style={{ gap: 8 }}>
                {npcs.length === 0 ? (
                  <span className="al-field__hint">No hay NPCs en la biblioteca todavía.</span>
                ) : (
                  npcs.map((n) => {
                    const active = selectedNpcIds.includes(n.id);
                    return (
                      <button
                        key={n.id}
                        type="button"
                        className={`al-btn al-btn--sm ${active ? 'al-btn--primary' : 'al-btn--outline'}`}
                        onClick={() => toggleId(selectedNpcIds, n.id, setSelectedNpcIds)}
                      >
                        {n.name}
                      </button>
                    );
                  })
                )}
              </div>
            </div>

            <div className="al-field">
              <label className="al-field__label">Localizaciones iniciales ({selectedLocIds.length} seleccionadas)</label>
              <span className="al-field__hint">
                Marca abajo cuáles conoce ya el protagonista en el capítulo 1. Las demás permanecerán ocultas al jugador
                hasta descubrirlas, pero el narrador respetará su descripción canónica si aparecen.
              </span>
              <div className="al-row" style={{ gap: 8 }}>
                {locations.length === 0 ? (
                  <span className="al-field__hint">No hay localizaciones en la biblioteca todavía.</span>
                ) : (
                  locations.map((l) => {
                    const active = selectedLocIds.includes(l.id);
                    return (
                      <button
                        key={l.id}
                        type="button"
                        className={`al-btn al-btn--sm ${active ? 'al-btn--action' : 'al-btn--outline'}`}
                        onClick={() => toggleLocation(l.id)}
                      >
                        {l.name}
                      </button>
                    );
                  })
                )}
              </div>
              {selectedLocIds.length > 0 && (
                <div className="al-stack" style={{ gap: 6, marginTop: 8 }}>
                  <span className="al-field__hint" style={{ fontWeight: 600 }}>
                    Conocidas desde el capítulo 1 ({discoveredLocIds.length}):
                  </span>
                  <div className="al-row" style={{ gap: 6, flexWrap: 'wrap' }}>
                    {selectedLocIds.map((lid) => {
                      const loc = locations.find((x) => x.id === lid);
                      if (!loc) return null;
                      const known = discoveredLocIds.includes(lid);
                      return (
                        <button
                          key={lid}
                          type="button"
                          className={`al-btn al-btn--sm ${known ? 'al-btn--primary' : 'al-btn--ghost'}`}
                          onClick={() => toggleId(discoveredLocIds, lid, setDiscoveredLocIds)}
                        >
                          <Eye size={13} />
                          {loc.name} · {known ? 'Conocido' : 'Por descubrir'}
                        </button>
                      );
                    })}
                  </div>
                </div>
              )}
            </div>
          </div>
        )}

        {step === 3 && (
          <div className="al-stack">
            <div className="al-banner al-banner--info">
              <div className="al-banner__left">
                <Sparkles size={18} color="var(--azure-600)" />
                <div style={{ fontSize: 'var(--text-sm)' }}>
                  El narrador puede proponer objetivos de historia a partir de tu premisa. Después quedarán ocultos
                  durante el juego y solo serán visibles en <strong>Gestionar historia</strong>.
                </div>
              </div>
              <button
                type="button"
                className="al-btn al-btn--action al-btn--sm"
                onClick={handleGenerateGoals}
                disabled={generatingGoals}
              >
                <Wand2 size={14} />
                {generatingGoals ? 'Generando...' : 'Generar con IA'}
              </button>
            </div>

            <div className="al-stack" style={{ gap: 10 }}>
              {draftGoals.map((g, idx) => (
                <div key={idx} className="al-card al-card--solid" style={{ padding: '0.9rem 1rem', gap: 8 }}>
                  <div className="al-row" style={{ justifyContent: 'space-between' }}>
                    <Badge tone="aqua">Objetivo de historia #{idx + 1}</Badge>
                    <button
                      type="button"
                      className="al-icon-btn al-icon-btn--danger"
                      onClick={() => setDraftGoals((prev) => prev.filter((_, i) => i !== idx))}
                      title="Quitar objetivo"
                    >
                      <Trash2 size={14} />
                    </button>
                  </div>
                  <input
                    className="al-input"
                    value={g.text}
                    onChange={(e) =>
                      setDraftGoals((prev) =>
                        prev.map((item, i) => (i === idx ? { ...item, text: e.target.value } : item)),
                      )
                    }
                  />
                  {g.rationale && <div className="al-field__hint">{g.rationale}</div>}
                </div>
              ))}
            </div>

            <div className="al-row">
              <input
                className="al-input"
                style={{ flex: 1 }}
                placeholder="Añadir un objetivo de historia manualmente..."
                value={newGoalText}
                onChange={(e) => setNewGoalText(e.target.value)}
                onKeyDown={(e) => e.key === 'Enter' && (e.preventDefault(), addManualGoal())}
              />
              <button type="button" className="al-btn al-btn--outline al-btn--sm" onClick={addManualGoal}>
                <Plus size={14} />
                Añadir
              </button>
            </div>
          </div>
        )}
      </Dialog>

      <Dialog
        open={dupSource !== null}
        wide
        eyebrow="DUPLICAR DESDE CERO"
        title={dupSource ? `Nueva partida a partir de «${dupSource.title}»` : 'Duplicar historia'}
        onClose={() => setDupSource(null)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setDupSource(null)}>
              Cancelar
            </button>
            <button type="button" className="al-btn al-btn--primary" onClick={handleDuplicate} disabled={duplicating}>
              <Copy size={14} />
              {duplicating ? 'Duplicando...' : 'Crear copia limpia'}
            </button>
          </>
        }
      >
        <div className="al-stack">
          <p className="al-field__hint">
            Se copiarán los metadatos, el reparto inicial y las localizaciones de esta historia en una partida nueva
            desde el capítulo 1, sin hechos, recuerdos, eventos ni capítulos anteriores.
          </p>
          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Título</label>
              <input className="al-input" value={dupTitle} onChange={(e) => setDupTitle(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Idioma</label>
              <select className="al-select" value={dupLanguage} onChange={(e) => setDupLanguage(e.target.value)}>
                <option value="es">Español (es)</option>
                <option value="en">Inglés (en)</option>
              </select>
            </div>
          </div>
          <div className="al-field">
            <label className="al-field__label">Premisa (puedes ajustarla antes de empezar)</label>
            <textarea
              className="al-textarea"
              rows={3}
              value={dupPremise}
              onChange={(e) => setDupPremise(e.target.value)}
            />
          </div>
          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Tono</label>
              <input className="al-input" value={dupTone} onChange={(e) => setDupTone(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Estilo visual (M2)</label>
              <input className="al-input" value={dupVisualStyle} onChange={(e) => setDupVisualStyle(e.target.value)} />
            </div>
          </div>
          <div className="al-grid--two">
            <div className="al-field">
              <label className="al-field__label">Reglas del narrador</label>
              <textarea className="al-textarea" rows={2} value={dupRules} onChange={(e) => setDupRules(e.target.value)} />
            </div>
            <div className="al-field">
              <label className="al-field__label">Límites de contenido</label>
              <textarea className="al-textarea" rows={2} value={dupLimits} onChange={(e) => setDupLimits(e.target.value)} />
            </div>
          </div>
          <SwitchField
            label="Copiar objetivos de historia originales"
            hint="Los objetivos de arco definidos por el usuario volverán al estado Activo."
            checked={dupCopyGoals}
            onChange={setDupCopyGoals}
          />
        </div>
      </Dialog>
    </>
  );
}
