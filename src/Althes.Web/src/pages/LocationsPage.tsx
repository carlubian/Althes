import { useContext, useEffect, useMemo, useState } from 'react';
import { Image, MapPin, Pencil, Plus, Search, Trash2, Upload } from 'lucide-react';
import { api, getImageUrl } from '../api/client';
import type { LocationDto, LocationUpsertRequest } from '../api/types';
import { ShellContext } from '../components/AppShell';
import { Badge, Dialog, EmptyState, useToast } from '../components/ui';

const EMPTY_FORM: LocationUpsertRequest & { tagsText: string } = {
  name: '',
  description: '',
  atmosphere: '',
  notableElements: '',
  tags: [],
  tagsText: '',
};

export function LocationsPage() {
  const { refreshHealth } = useContext(ShellContext);
  const { notify } = useToast();

  const [items, setItems] = useState<LocationDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [query, setQuery] = useState('');

  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<LocationDto | null>(null);
  const [form, setForm] = useState(EMPTY_FORM);
  const [saving, setSaving] = useState(false);
  const [uploadingImage, setUploadingImage] = useState(false);

  const load = async () => {
    setLoading(true);
    try {
      setItems(await api.listLocations());
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudieron cargar las localizaciones.', 'error');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void load();
  }, []);

  const visible = useMemo(() => {
    if (!query.trim()) return items;
    const q = query.trim().toLowerCase();
    return items.filter((l) =>
      `${l.name} ${l.description} ${l.atmosphere} ${l.notableElements} ${l.tags.join(' ')}`
        .toLowerCase()
        .includes(q),
    );
  }, [items, query]);

  const openCreate = () => {
    setEditing(null);
    setForm(EMPTY_FORM);
    setDialogOpen(true);
  };

  const openEdit = (loc: LocationDto) => {
    setEditing(loc);
    setForm({
      name: loc.name,
      description: loc.description,
      atmosphere: loc.atmosphere,
      notableElements: loc.notableElements,
      tags: loc.tags,
      tagsText: loc.tags.join(', '),
    });
    setDialogOpen(true);
  };

  const handleSave = async () => {
    if (!form.name.trim()) {
      notify('Escribe un nombre para la localización.', 'gold');
      return;
    }
    setSaving(true);
    try {
      const payload: LocationUpsertRequest = {
        name: form.name.trim(),
        description: form.description,
        atmosphere: form.atmosphere,
        notableElements: form.notableElements,
        tags: form.tagsText
          .split(',')
          .map((t) => t.trim())
          .filter(Boolean),
      };

      if (editing) {
        await api.updateLocation(editing.id, payload);
        notify(`Localización «${payload.name}» actualizada.`, 'success');
      } else {
        await api.createLocation(payload);
        notify(`Localización «${payload.name}» añadida a la biblioteca.`, 'success');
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

  const handleDelete = async (loc: LocationDto) => {
    if (!window.confirm(`¿Eliminar «${loc.name}» de la biblioteca? Las historias que ya la usan conservarán su copia.`))
      return;
    try {
      await api.deleteLocation(loc.id);
      notify(`«${loc.name}» eliminada.`, 'info');
      await load();
      await refreshHealth();
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo eliminar.', 'error');
    }
  };

  const handleUploadLocationImage = async (file: File | undefined) => {
    if (!editing || !file) return;
    setUploadingImage(true);
    try {
      const updated = await api.uploadLocationImage(editing.id, file);
      setEditing(updated);
      setItems((prev) => prev.map((x) => (x.id === updated.id ? updated : x)));
      notify('Foto de referencia subida correctamente.', 'success');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo subir la imagen.', 'error');
    } finally {
      setUploadingImage(false);
    }
  };

  const handleDeleteLocationImage = async () => {
    if (!editing || !editing.referenceImagePath) return;
    try {
      const updated = await api.deleteLocationImage(editing.id);
      setEditing(updated);
      setItems((prev) => prev.map((x) => (x.id === updated.id ? updated : x)));
      notify('Foto de referencia eliminada.', 'info');
    } catch (err) {
      notify(err instanceof Error ? err.message : 'No se pudo eliminar la imagen.', 'error');
    }
  };

  return (
    <>
      <div className="al-toolbar">
        <div className="al-search-wrap">
          <Search size={16} />
          <input
            className="al-input"
            placeholder="Buscar localización, atmósfera o etiqueta..."
            value={query}
            onChange={(e) => setQuery(e.target.value)}
          />
        </div>
        <button type="button" className="al-btn al-btn--primary" onClick={openCreate}>
          <Plus size={16} />
          Nueva localización
        </button>
      </div>

      {loading ? (
        <div className="al-card al-card--solid">Cargando localizaciones...</div>
      ) : visible.length === 0 ? (
        <EmptyState
          icon={<MapPin size={38} />}
          title="Sin localizaciones todavía"
          description="Define escenarios y lugares reutilizables para incorporarlos a cualquier historia sin mezclar su estado entre partidas."
          action={
            <button type="button" className="al-btn al-btn--primary" onClick={openCreate}>
              <Plus size={16} />
              Crear primera localización
            </button>
          }
        />
      ) : (
        <div className="al-grid">
          {visible.map((loc) => {
            const imgUrl = getImageUrl(loc.referenceImagePath);
            return (
              <article key={loc.id} className="al-card al-card--interactive">
                {imgUrl && (
                  <div className="al-ref-thumb">
                    <img src={imgUrl} alt={loc.name} />
                  </div>
                )}
                <div className="al-card__header">
                  <div>
                    <h3 className="al-card__title">{loc.name}</h3>
                    {loc.atmosphere && <div className="al-card__sub">{loc.atmosphere}</div>}
                  </div>
                  <div className="al-row" style={{ gap: 2 }}>
                    <button type="button" className="al-icon-btn" onClick={() => openEdit(loc)} title="Editar">
                      <Pencil size={15} />
                    </button>
                    <button
                      type="button"
                      className="al-icon-btn al-icon-btn--danger"
                      onClick={() => handleDelete(loc)}
                      title="Eliminar"
                    >
                      <Trash2 size={15} />
                    </button>
                  </div>
                </div>

                <p className="al-clamp-2" style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                  {loc.description || 'Sin descripción.'}
                </p>

                {loc.notableElements && (
                  <div style={{ fontSize: 'var(--text-xs)', color: 'var(--text-secondary)' }}>
                    <strong style={{ color: 'var(--text-primary)' }}>Elementos notables: </strong>
                    {loc.notableElements}
                  </div>
                )}

                <div className="al-row" style={{ gap: 6 }}>
                  {loc.referenceImagePath && (
                    <Badge tone="aqua">
                      <Image size={11} />
                      Foto ref.
                    </Badge>
                  )}
                  {loc.tags.map((t) => (
                    <Badge key={t} tone="azure">
                      {t}
                    </Badge>
                  ))}
                </div>
              </article>
            );
          })}
        </div>
      )}

      <Dialog
        open={dialogOpen}
        eyebrow="BIBLIOTECA DE LOCALIZACIONES"
        title={editing ? `Editar «${editing.name}»` : 'Nueva localización'}
        onClose={() => setDialogOpen(false)}
        footer={
          <>
            <button type="button" className="al-btn al-btn--ghost" onClick={() => setDialogOpen(false)}>
              Cancelar
            </button>
            <button type="button" className="al-btn al-btn--primary" onClick={handleSave} disabled={saving}>
              {saving ? 'Guardando...' : editing ? 'Guardar cambios' : 'Crear localización'}
            </button>
          </>
        }
      >
        <div className="al-grid--two">
          <div className="al-field">
            <label className="al-field__label">Nombre</label>
            <input
              className="al-input"
              placeholder="Ej. Archivo Marítimo de Calabrisa"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
            />
          </div>
          <div className="al-field">
            <label className="al-field__label">Etiquetas (separadas por comas)</label>
            <input
              className="al-input"
              placeholder="Ej. puerto, interior, archivo"
              value={form.tagsText}
              onChange={(e) => setForm({ ...form, tagsText: e.target.value })}
            />
          </div>
        </div>

        <div className="al-field">
          <label className="al-field__label">Descripción</label>
          <textarea
            className="al-textarea"
            rows={3}
            placeholder="Arquitectura, distribución, función del lugar."
            value={form.description}
            onChange={(e) => setForm({ ...form, description: e.target.value })}
          />
        </div>

        <div className="al-field">
          <label className="al-field__label">Atmósfera</label>
          <input
            className="al-input"
            placeholder="Ej. Silenciosa, olor a salitre y papel húmedo, luz cálida de tarde."
            value={form.atmosphere}
            onChange={(e) => setForm({ ...form, atmosphere: e.target.value })}
          />
        </div>

        <div className="al-field">
          <label className="al-field__label">Elementos notables</label>
          <textarea
            className="al-textarea"
            rows={2}
            placeholder="Objetos, accesos, detalles clave que el narrador puede aprovechar."
            value={form.notableElements}
            onChange={(e) => setForm({ ...form, notableElements: e.target.value })}
          />
        </div>

        <hr className="al-divider" />

        <div className="al-stack" style={{ gap: 10 }}>
          <div>
            <div className="al-field__label">Foto de referencia (Milestone 2)</div>
            <div className="al-field__hint">
              Se copia de forma independiente al añadir este lugar a una historia y guía la arquitectura e iluminación de las escenas.
            </div>
          </div>

          {editing ? (
            <div className="al-ref-preview">
              {getImageUrl(editing.referenceImagePath) ? (
                <img
                  className="al-ref-preview__img"
                  src={getImageUrl(editing.referenceImagePath)!}
                  alt={editing.name}
                />
              ) : (
                <span style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                  Sin foto de referencia todavía.
                </span>
              )}
              <div className="al-row" style={{ justifyContent: 'space-between' }}>
                <label className="al-btn al-btn--outline al-btn--sm al-upload-label">
                  <Upload size={14} />
                  {uploadingImage
                    ? 'Subiendo...'
                    : editing.referenceImagePath
                      ? 'Reemplazar foto'
                      : 'Subir foto'}
                  <input
                    type="file"
                    accept="image/png,image/jpeg,image/webp"
                    disabled={uploadingImage}
                    onChange={(e) => {
                      const file = e.target.files?.[0];
                      e.target.value = '';
                      void handleUploadLocationImage(file);
                    }}
                  />
                </label>
                {editing.referenceImagePath && (
                  <button
                    type="button"
                    className="al-btn al-btn--ghost al-btn--sm"
                    onClick={handleDeleteLocationImage}
                  >
                    <Trash2 size={14} />
                    Quitar foto
                  </button>
                )}
              </div>
            </div>
          ) : (
            <div className="al-portrait-slot">
              <span style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                Guarda la localización primero para subir su foto de referencia.
              </span>
            </div>
          )}
        </div>
      </Dialog>
    </>
  );
}
