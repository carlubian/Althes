import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ArrowLeft, BookOpen, MapPin, Play, ShieldAlert, Star, Users } from 'lucide-react';
import { api } from '../api/client';
import type { StoryOverviewDto } from '../api/types';
import { Badge, EmptyState, getInitials, useToast } from '../components/ui';

export function StoryOverviewPage() {
  const { storyId } = useParams();
  const { notify } = useToast();
  const [data, setData] = useState<StoryOverviewDto | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!storyId) return;
    setLoading(true);
    api
      .getStoryOverview(storyId)
      .then(setData)
      .catch((err) => notify(err instanceof Error ? err.message : 'No se pudo cargar la historia.', 'error'))
      .finally(() => setLoading(false));
  }, [storyId]);

  if (loading) return <div className="al-card al-card--solid">Cargando resumen de historia...</div>;
  if (!data) {
    return (
      <EmptyState
        icon={<BookOpen size={38} />}
        title="Historia no encontrada"
        description="Es posible que haya sido eliminada."
        action={
          <Link to="/stories" className="al-btn al-btn--outline">
            Volver a Historias
          </Link>
        }
      />
    );
  }

  const { story, protagonist, knownCast, discoveredLocations, chapters } = data;
  const openChapter = chapters.find((c) => c.status === 'Open');
  const nextChapterNum = chapters.length > 0 ? Math.max(...chapters.map((c) => c.number)) + 1 : 1;

  return (
    <>
      <div className="al-toolbar">
        <Link to="/stories" className="al-btn al-btn--ghost al-btn--sm">
          <ArrowLeft size={15} />
          Volver a historias
        </Link>
        <div className="al-row">
          <Link to={`/stories/${story.id}/manage`} className="al-btn al-btn--secondary al-btn--sm">
            <ShieldAlert size={15} />
            Gestionar historia (incluye secretos y objetivos)
          </Link>
          <Link to={`/stories/${story.id}/play`} className="al-btn al-btn--primary al-btn--sm">
            <Play size={15} />
            {openChapter ? `Continuar capítulo ${openChapter.number}` : `Jugar capítulo ${nextChapterNum}`}
          </Link>
        </div>
      </div>

      <section className="al-card">
        <div className="al-card__header">
          <div>
            <div className="eyebrow">VISTA SEGURA SIN SPOILERS</div>
            <h2 style={{ fontSize: 'var(--text-3xl)', marginTop: 4 }}>{story.title}</h2>
          </div>
          <div className="al-row" style={{ gap: 6 }}>
            <Badge tone="aqua">{story.language.toUpperCase()}</Badge>
            {story.tone && <Badge tone="azure">{story.tone}</Badge>}
            {story.visualStyle && <Badge tone="gold">{story.visualStyle}</Badge>}
          </div>
        </div>
        <p style={{ fontSize: 'var(--text-md)', lineHeight: 1.65 }}>
          {story.premise || 'Esta historia aún no tiene premisa redactada.'}
        </p>
        <div className="al-row" style={{ gap: 8 }}>
          <Badge tone="sea">{data.publicFactCount} hechos públicos</Badge>
          <Badge>{data.publicEventCount} eventos conocidos</Badge>
          <Badge>{chapters.length} capítulos</Badge>
        </div>
      </section>

      <div className="al-grid--two">
        <section className="al-card al-card--solid">
          <div className="al-card__header">
            <div>
              <div className="eyebrow">PROTAGONISTA</div>
              <h3 className="al-card__title">{protagonist?.name ?? 'Sin protagonista'}</h3>
            </div>
            <Badge tone="gold">
              <Star size={11} />
              Protagonista
            </Badge>
          </div>
          {protagonist ? (
            <>
              <p style={{ fontSize: 'var(--text-sm)', color: 'var(--text-secondary)' }}>
                {protagonist.shortDescription || 'Sin descripción.'}
              </p>
              {protagonist.physicalAppearance && (
                <div style={{ fontSize: 'var(--text-xs)', color: 'var(--text-secondary)' }}>
                  <strong style={{ color: 'var(--text-primary)' }}>Apariencia: </strong>
                  {protagonist.physicalAppearance}
                </div>
              )}
            </>
          ) : (
            <p className="al-field__hint">Asigna un protagonista desde Gestionar historia.</p>
          )}
        </section>

        <section className="al-card al-card--solid">
          <div className="al-card__header">
            <div>
              <div className="eyebrow">CAPÍTULOS</div>
              <h3 className="al-card__title">Progreso narrativo</h3>
            </div>
            <Badge>{chapters.length}</Badge>
          </div>
          {chapters.length === 0 ? (
            <p className="al-field__hint">
              Aún no se ha jugado ningún capítulo. Pulsa «Jugar capítulo 1» arriba para iniciar la partida.
            </p>
          ) : (
            <div className="al-stack" style={{ gap: 10 }}>
              {chapters.map((ch) => (
                <div key={ch.id} className="al-switch-row">
                  <div>
                    <div className="al-field__label">
                      Capítulo {ch.number}
                      {ch.title ? `: ${ch.title}` : ''}
                    </div>
                    <div className="al-field__hint">{ch.summary || ch.openingSituation || 'En curso'}</div>
                  </div>
                  <Badge tone={ch.status === 'Closed' ? 'sea' : 'aqua'}>
                    {ch.status === 'Closed' ? 'Cerrado' : 'Abierto'}
                  </Badge>
                </div>
              ))}
            </div>
          )}
        </section>
      </div>

      <div className="al-grid--two">
        <section className="al-card al-card--solid">
          <div className="al-card__header">
            <div className="al-row">
              <Users size={18} color="var(--accent)" />
              <h3 className="al-card__title">Personajes conocidos</h3>
            </div>
            <Badge>{knownCast.length}</Badge>
          </div>
          {knownCast.length === 0 ? (
            <p className="al-field__hint">
              Los personajes no introducidos permanecen ocultos hasta que aparecen en un capítulo o los inspeccionas en
              Gestionar historia.
            </p>
          ) : (
            <div className="al-stack" style={{ gap: 10 }}>
              {knownCast.map((m) => (
                <div key={m.id} className="al-row">
                  <span className="al-avatar">{getInitials(m.name)}</span>
                  <div style={{ flex: 1 }}>
                    <div className="al-field__label">{m.name}</div>
                    <div className="al-field__hint">{m.shortDescription || 'Sin descripción'}</div>
                  </div>
                  <Badge tone="aqua">{m.status}</Badge>
                </div>
              ))}
            </div>
          )}
        </section>

        <section className="al-card al-card--solid">
          <div className="al-card__header">
            <div className="al-row">
              <MapPin size={18} color="var(--action)" />
              <h3 className="al-card__title">Lugares descubiertos</h3>
            </div>
            <Badge>{discoveredLocations.length}</Badge>
          </div>
          {discoveredLocations.length === 0 ? (
            <p className="al-field__hint">Todavía no se han descubierto localizaciones durante la partida.</p>
          ) : (
            <div className="al-stack" style={{ gap: 10 }}>
              {discoveredLocations.map((loc) => (
                <div key={loc.id} className="al-switch-row">
                  <div>
                    <div className="al-field__label">{loc.name}</div>
                    <div className="al-field__hint">{loc.atmosphere || loc.description}</div>
                  </div>
                  <Badge tone="sea">Descubierto</Badge>
                </div>
              ))}
            </div>
          )}
        </section>
      </div>
    </>
  );
}
