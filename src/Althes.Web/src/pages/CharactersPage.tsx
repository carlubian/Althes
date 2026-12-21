import { useContext, useEffect, useMemo, useState } from 'react';
import { Image, Pencil, Plus, Search, Sparkles, Star, Trash2, Upload, Users } from 'lucide-react';
import { api, getImageUrl } from '../api/client';
import type { CharacterDto, CharacterUpsertRequest, Portrait } from '../api/types';
import { ShellContext } from '../components/AppShell';
import { Badge, Dialog, EmptyState, getInitials, SwitchField, useToast } from '../components/ui';

type FilterTab = 'all' | 'protagonists' | 'npcs';

const EMPTY_FORM: CharacterUpsertRequest & { tagsText: string } = {
  name: '',
  isProtagonist: false,
  shortDescription: '',
  personality: '',
  preferences: '',
  wayOfSpeaking: '',
  physicalAppearance: '',
  tags: [],
  tagsText: '',
};

export function CharactersPage() {
  const { refreshHealth } = useContext(ShellContext);
  const { notify } = useToast();

  const [items, setItems] = useState<CharacterDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [filter, setFilter] = useState<FilterTab>('all');
  const [query, setQuery] = useState('');

  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<CharacterDto | null>(null);
  const [form, setForm] = useState(EMPTY_FORM);
  const [saving, setSaving] = useState(false);
  const [newPortraitStyle, setNewPortraitStyle] = useState('realistic');
  const [uploadingPortrait, setUploadingPortrait] = useState(false);

  const load = async () => {
    setLoading(true);
    try {
      const data = await api.listCharacters();
      setItems(data);
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudieron cargar los personajes.', 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void load();
  }, []);

  const visible = useMemo(() => {
    return items.filter((c) => {
      if (filter === 'protagonists' && !c.isProtagonist) return false;
      if (filter === 'npcs' && c.isProtagonist) return false;
      if (query.trim()) {
        const q = query.trim().toLowerCase();
        const hay = `${c.name} ${c.shortDescription} ${c.personality} ${c.tags.join(' ')}`.toLowerCase();
        if (!hay.includes(q)) return false;
      }
      return true;
    });
  }, [items, filter, query]);

  const openCreate = (asProtagonist = false) => {
    setEditing(null);
    setForm({ ...EMPTY_FORM, isProtagonist: asProtagonist });
    setNewPortraitStyle('realistic');
    setDialogOpen(true);
  };

  const openEdit = (c: CharacterDto) => {
    setEditing(c);
    setForm({
      name: c.name,
      isProtagonist: c.isProtagonist,
      shortDescription: c.shortDescription,
      personality: c.personality,
      preferences: c.preferences,
      wayOfSpeaking: c.wayOfSpeaking,
      physicalAppearance: c.physicalAppearance,
      tags: c.tags,
      tagsText: c.tags.join(', '),
    });
    setNewPortraitStyle('realistic');
    setDialogOpen(true);
  };

  const handleSave = async () => {
    if (!form.name.trim()) {
      notify('Escribe un nombre para el personaje.', 'gold');
      return;
    }
    setSaving(true);
    try {
      const payload: CharacterUpsertRequest = {
        name: form.name.trim(),
        isProtagonist: form.isProtagonist,
        shortDescription: form.shortDescription,
        personality: form.personality,
        preferences: form.preferences,
        wayOfSpeaking: form.wayOfSpeaking,
        physicalAppearance: form.physicalAppearance,
        tags: form.tagsText
          .split(',')
          .map((t) => t.trim())
          .filter(Boolean),
      };

      if (editing) {
        await api.updateCharacter(editing.id, payload);
        notify(`Personaje «${payload.name}» actualizado.`, 'success');
      } else {
        await api.createCharacter(payload);
        notify(`Personaje «${payload.name}» añadido a la biblioteca.`, 'success');
      }
      setDialogOpen(false);
      await load();
      await refreshHealth();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'Error al guardar.', 'error');
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (c: CharacterDto) => {
    if (!window.confirm(`¿Eliminar a «${c.name}» de la biblioteca? Las historias existentes conservarán su propia copia.`))
      return;
    try {
      await api.deleteCharacter(c.id);
      notify(`«${c.name}» eliminado de la biblioteca.`, 'info');
      await load();
      await refreshHealth();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo eliminar.', 'error');
    }
  };

  const handleUploadPortrait = async (file: File | undefined) => {
    if (!editing || !file) return;
    setUploadingPortrait(true);
    try {
      const style = newPortraitStyle.trim() || 'realistic';
      const created = await api.uploadPortrait(editing.id, file, {
        visualStyle: style,
        isPrimary: editing.portraits.length === 0,
      });
      const updatedPortraits = created.isPrimary
        ? [
            ...editing.portraits.map((p) =>
              p.visualStyle.toLowerCase() === created.visualStyle.toLowerCase()
                ? { ...p, isPrimary: false }
                : p,
            ),
            created,
          ]
        : [...editing.portraits, created];
      const updatedEditing = { ...editing, portraits: updatedPortraits };
      setEditing(updatedEditing);
      setItems((prev) => prev.map((x) => (x.id === editing.id ? updatedEditing : x)));
      notify('Retrato subido correctamente.', 'success');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo subir el retrato.', 'error');
    } finally {
      setUploadingPortrait(false);
    }
  };

  const handleSetPrimaryPortrait = async (portrait: Portrait) => {
    if (!editing) return;
    try {
      const updated = await api.setPrimaryPortrait(editing.id, portrait.id);
      const updatedPortraits = editing.portraits.map((p) => {
        if (p.id === updated.id) return updated;
        if (p.visualStyle.toLowerCase() === updated.visualStyle.toLowerCase()) {
          return { ...p, isPrimary: false };
        }
        return p;
      });
      const updatedEditing = { ...editing, portraits: updatedPortraits };
      setEditing(updatedEditing);
      setItems((prev) => prev.map((x) => (x.id === editing.id ? updatedEditing : x)));
      notify('Retrato marcado como principal.', 'success');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo cambiar el retrato principal.', 'error');
    }
  };

  const handleRemovePortraitSlot = async (portraitId: string) => {
    if (!editing) return;
    try {
      await api.deletePortraitSlot(editing.id, portraitId);
      const updatedEditing = { ...editing, portraits: editing.portraits.filter((p) => p.id !== portraitId) };
      setEditing(updatedEditing);
      setItems((prev) => prev.map((x) => (x.id === editing.id ? updatedEditing : x)));
      notify('Retrato eliminado.', 'info');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo eliminar el retrato.', 'error');
    }
  };

  const getPrimaryPortraitUrl = (c: CharacterDto): string | null => {
    const primary = c.portraits.find((p) => p.isPrimary) ?? c.portraits[0];
    return primary ? getImageUrl(primary.filePath) : null;
  };

  return (
    <>
      <div className="al-toolbar">
        <div className="al-tabs" role="tablist">
          <button
            type="button"
            className={`al-tab ${filter === 'all' ? 'is-active' : ''}`}
            onClick={() => setFilter('all')}
          >
            Todos ({items.length})
          </button>
          <button
            type="button"
            className={`al-tab ${filter === 'protagonists' ? 'is-active' : ''}`}
            onClick={() => setFilter('protagonists')}
          >
            <Star size={14} />
            Protagonistas ({items.filter((i) => i.isProtagonist).length})
          </button>
          <button
            type="button"
            className={`al-tab ${filter === 'npcs' ? 'is-active' : ''}`}
            onClick={() => setFilter('npcs')}
          >
            NPCs ({items.filter((i) => !i.isProtagonist).length})
          </button>
        </div>

        <div className="al-row">
          <div className="al-search-wrap">
            <Search size={16} />
            <input
              className="al-input"
              placeholder="Buscar personaje o etiqueta..."
              value={query}
              onChange={(e) => setQuery(e.target.value)}
            />
          </div>
          <button type="button" className="al-btn al-btn--primary" onClick={() => openCreate(filter === 'protagonists')}>
            <Plus size={16} />
            Nuevo personaje
          </button>
        </div>
      </div>

      {loading ? (
        <div className="al-card al-card--solid">Cargando biblioteca de personajes...</div>
      ) : visible.length === 0 ? (
        <EmptyState
          icon={<Users size={38} />}
          title="No hay personajes en esta vista"
          description="Crea personajes reutilizables. Marca como protagonista a los que el jugador podrá encarnar; el resto aparecerá disponible como NPC."
          action={
            <button type="button" className="al-btn al-btn--primary" onClick={() => openCreate(true)}>
              <Plus size={16} />
              Crear primer personaje
            </button>
          }
        />
      ) : (
        <div className="al-grid">
          {visible.map((c) => (
            <article
              key={c.id}
              className={`al-card al-card--interactive ${c.isProtagonist ? 'al-card--gold' : ''}`}
            >
              <div className="al-card__header">
                <div className="al-row" style={{ flexWrap: 'nowrap' }}>
                  {(() => {
                    const thumbUrl = getPrimaryPortraitUrl(c);
                    return thumbUrl ? (
                      <span className={`al-avatar al-avatar--img ${c.isProtagonist ? 'al-avatar--gold' : ''}`}>
                        <img src={thumbUrl} alt={c.name} />
                      </span>
                    ) : (
                      <span className={`al-avatar ${c.isProtagonist ? 'al-avatar--gold' : ''}`}>
                        {getInitials(c.name)}
                      </span>
                    );
                  })()}
                  <div>
                    <h3 className="al-card__title">{c.name}</h3>
                    <div className="al-row" style={{ gap: 6, marginTop: 4 }}>
                      {c.isProtagonist ? (
                        <Badge tone="gold">
                          <Star size={11} />
                          Protagonista
                        </Badge>
                      ) : (
                        <Badge tone="aqua">NPC</Badge>
                      )}
                      <Badge>
                        <Image size={11} />
                        {c.portraits.length} {c.portraits.length === 1 ? 'retrato' : 'retratos'}
                      </Badge>
                    </div>
                  </div>
                </div>
                <div className="al-row" style={{ gap: 2 }}>
                  <button type="button" className="al-icon-btn" onClick={() => openEdit(c)} title="Editar">
                    <Pencil size={15} />
                  </button>
                  <button
                    type="button"
                    className="al-icon-btn al-icon-btn--danger"
                    onClick={() => handleDelete(c)}
                    title="Eliminar"
                  >
                    <Trash2 size={15} />
                  </button>
                </div>
              </div>

              <p className="al-clamp-2" style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                {c.shortDescription || 'Sin descripción breve.'}
              </p>

              {c.physicalAppearance && (
                <div style={{ fontSize: 'var(--text-xs)', color: 'var(--text-secondary)' }}>
                  <strong style={{ color: 'var(--text-primary)' }}>Apariencia: </strong>
                  {c.physicalAppearance.slice(0, 110)}
                  {c.physicalAppearance.length > 110 ? '…' : ''}
                </div>
              )}

              {c.tags.length > 0 && (
                <div className="al-row" style={{ gap: 6 }}>
                  {c.tags.map((tag) => (
                    <Badge key={tag} tone="azure">
                      {tag}
                    </Badge>
                  ))}
                </div>
              )}
            </article>
          ))}
        </div>
      )}

      <Dialog
        open={dialogOpen}
        wide
        eyebrow="BIBLIOTECA DE PERSONAJES"
        title={editing ? `Editar a ${editing.name}` : 'Nuevo personaje'}
        onClose={() => setDialogOpen(false)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setDialogOpen(false)}>
              Cancelar
            </button>
            <button type="button" className="al-btn al-btn--primary" onClick={handleSave} disabled={saving}>
              {saving ? 'Guardando...' : editing ? 'Guardar cambios' : 'Crear personaje'}
            </button>
          </>
        }
      >
        <div className="al-grid--two">
          <div className="al-field">
            <label className="al-field__label">Nombre</label>
            <input
              className="al-input"
              placeholder="Ej. Elena Vance"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
            />
          </div>
          <div className="al-field">
            <label className="al-field__label">Etiquetas (separadas por comas)</label>
            <input
              className="al-input"
              placeholder="Ej. puerto, investigadora, misterio"
              value={form.tagsText}
              onChange={(e) => setForm({ ...form, tagsText: e.target.value })}
            />
          </div>
        </div>

        <SwitchField
          label="Marcar como protagonista"
          hint="Los protagonistas no se ofrecen como NPCs y el narrador nunca los introduce por su cuenta."
          checked={form.isProtagonist}
          onChange={(v) => setForm({ ...form, isProtagonist: v })}
        />

        <div className="al-field">
          <label className="al-field__label">Descripción breve</label>
          <textarea
            className="al-textarea"
            rows={2}
            placeholder="Resumen conciso de quién es y cuál es su papel."
            value={form.shortDescription}
            onChange={(e) => setForm({ ...form, shortDescription: e.target.value })}
          />
        </div>

        <div className="al-grid--two">
          <div className="al-field">
            <label className="al-field__label">Personalidad</label>
            <textarea
              className="al-textarea"
              rows={3}
              placeholder="Rasgos de carácter, reacciones habituales, temperamento."
              value={form.personality}
              onChange={(e) => setForm({ ...form, personality: e.target.value })}
            />
          </div>
          <div className="al-field">
            <label className="al-field__label">Preferencias y motivaciones</label>
            <textarea
              className="al-textarea"
              rows={3}
              placeholder="Qué valora, qué evita, intereses o lealtades."
              value={form.preferences}
              onChange={(e) => setForm({ ...form, preferences: e.target.value })}
            />
          </div>
        </div>

        <div className="al-field">
          <label className="al-field__label">Forma de hablar</label>
          <input
            className="al-input"
            placeholder="Ej. Directa, frases cortas, ironía seca."
            value={form.wayOfSpeaking}
            onChange={(e) => setForm({ ...form, wayOfSpeaking: e.target.value })}
          />
        </div>

        <hr className="al-divider" />

        <div className="al-field">
          <div className="eyebrow">CONSISTENCIA VISUAL (M2)</div>
          <label className="al-field__label">Apariencia física</label>
          <span className="al-field__hint">
            Se mantiene separada de la personalidad para usarla en generación de retratos y escenas en Milestone 2.
          </span>
          <textarea
            className="al-textarea"
            rows={3}
            placeholder="Rasgos físicos, vestimenta habitual, edad aparente, detalles distintivos."
            value={form.physicalAppearance}
            onChange={(e) => setForm({ ...form, physicalAppearance: e.target.value })}
          />
        </div>

        <div className="al-stack" style={{ gap: 10 }}>
          <div className="al-row" style={{ justifyContent: 'space-between' }}>
            <div>
              <div className="al-field__label">Retratos de referencia (Milestone 2)</div>
              <div className="al-field__hint">
                Sube un retrato limpio de rostro y hombros (sin bordes ni interfaz de pantalla). Formatos PNG, JPEG o WebP (máx. 15 MB).
              </div>
            </div>
            <Badge tone="aqua">
              <Sparkles size={11} />
              ComfyUI M2
            </Badge>
          </div>

          {editing ? (
            <>
              {editing.portraits.length === 0 ? (
                <div className="al-portrait-slot">
                  <span style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                    Sin retratos subidos todavía.
                  </span>
                </div>
              ) : (
                <div className="al-portrait-grid">
                  {editing.portraits.map((p) => {
                    const url = getImageUrl(p.filePath);
                    return (
                      <div key={p.id} className={`al-portrait-card ${p.isPrimary ? 'is-primary' : ''}`}>
                        <div className="al-portrait-card__thumb">
                          {url ? <img src={url} alt={`${editing.name} (${p.visualStyle})`} /> : null}
                        </div>
                        <div className="al-portrait-card__meta">
                          <div className="al-row" style={{ gap: 6, justifyContent: 'space-between' }}>
                            <span style={{ fontWeight: 600, fontSize: 'var(--text-xs)' }}>{p.visualStyle}</span>
                            {p.isPrimary && <Badge tone="aqua">Principal</Badge>}
                          </div>
                        </div>
                        <div className="al-portrait-card__actions">
                          {!p.isPrimary ? (
                            <button
                              type="button"
                              className="al-btn al-btn--ghost al-btn--sm"
                              onClick={() => handleSetPrimaryPortrait(p)}
                              style={{ padding: '4px 8px', fontSize: 'var(--text-xs)' }}
                            >
                              <Star size={12} />
                              Principal
                            </button>
                          ) : (
                            <span />
                          )}
                          <button
                            type="button"
                            className="al-icon-btn al-icon-btn--danger"
                            onClick={() => handleRemovePortraitSlot(p.id)}
                            title="Eliminar retrato"
                          >
                            <Trash2 size={14} />
                          </button>
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}

              <div className="al-row">
                <input
                  className="al-input"
                  style={{ flex: 1 }}
                  placeholder="Estilo visual (ej. realistic)"
                  value={newPortraitStyle}
                  onChange={(e) => setNewPortraitStyle(e.target.value)}
                />
                <label className={`al-btn al-btn--outline al-btn--sm al-upload-label ${uploadingPortrait ? 'is-disabled' : ''}`}>
                  <Upload size={14} />
                  {uploadingPortrait ? 'Subiendo...' : 'Subir retrato'}
                  <input
                    type="file"
                    accept="image/png,image/jpeg,image/webp"
                    disabled={uploadingPortrait}
                    onChange={(e) => {
                      const file = e.target.files?.[0];
                      e.target.value = '';
                      void handleUploadPortrait(file);
                    }}
                  />
                </label>
              </div>
            </>
          ) : (
            <div className="al-portrait-slot">
              <span style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                Guarda el personaje primero para subir sus retratos de referencia.
              </span>
            </div>
          )}
        </div>
      </Dialog>
    </>
  );
}
