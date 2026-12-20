import { useContext, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { ArrowRight, BookOpen, Cpu, MapPin, ShieldAlert, Users } from 'lucide-react';
import { api } from '../api/client';
import type { StorySummaryDto } from '../api/types';
import { ShellContext } from '../components/AppShell';
import { Badge, EmptyState } from '../components/ui';

export function HomePage() {
  const { health } = useContext(ShellContext);
  const [stories, setStories] = useState<StorySummaryDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api
      .listStories()
      .then(setStories)
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  return (
    <>
      <section className="al-stats">
        <div className="al-stat">
          <div className="al-stat__top">
            <span className="al-stat__icon">
              <BookOpen size={18} />
            </span>
            <span className="al-stat__label">Historias</span>
          </div>
          <div className="al-stat__value">{health?.storyCount ?? 0}</div>
          <div className="al-stat__hint">Mundillos independientes</div>
        </div>

        <div className="al-stat al-stat--gold">
          <div className="al-stat__top">
            <span className="al-stat__icon">
              <Users size={18} />
            </span>
            <span className="al-stat__label">Personajes</span>
          </div>
          <div className="al-stat__value">{health?.characterCount ?? 0}</div>
          <div className="al-stat__hint">{health?.protagonistCount ?? 0} protagonistas en biblioteca</div>
        </div>

        <div className="al-stat al-stat--azure">
          <div className="al-stat__top">
            <span className="al-stat__icon">
              <MapPin size={18} />
            </span>
            <span className="al-stat__label">Localizaciones</span>
          </div>
          <div className="al-stat__value">{health?.locationCount ?? 0}</div>
          <div className="al-stat__hint">Escenarios reutilizables</div>
        </div>

        <div className="al-stat al-stat--sea">
          <div className="al-stat__top">
            <span className="al-stat__icon">
              <Cpu size={18} />
            </span>
            <span className="al-stat__label">Inferencia local</span>
          </div>
          <div className="al-stat__value" style={{ fontSize: 26, paddingTop: 6 }}>
            {health?.llmReachable ? 'En línea' : 'Sin conexión'}
          </div>
          <div className="al-stat__hint">{health?.defaultModel ?? 'llama.cpp'}</div>
        </div>
      </section>

      <section className="al-stack">
        <div className="al-toolbar">
          <div>
            <div className="eyebrow">RECIENTES</div>
            <h2 style={{ fontSize: 'var(--text-2xl)' }}>Tus historias</h2>
          </div>
          <div className="al-row">
            <Link to="/library/characters" className="al-btn al-btn--outline al-btn--sm">
              Abrir biblioteca
            </Link>
            <Link to="/stories" className="al-btn al-btn--primary al-btn--sm">
              Ir a historias
              <ArrowRight size={15} />
            </Link>
          </div>
        </div>

        {loading ? (
          <div className="al-card al-card--solid">Cargando historias...</div>
        ) : stories.length === 0 ? (
          <EmptyState
            icon={<BookOpen size={36} />}
            title="Aún no hay historias creadas"
            description="Crea primero al menos un protagonista en la biblioteca de personajes y después da forma a tu primera historia."
            action={
              <div className="al-row">
                <Link to="/library/characters" className="al-btn al-btn--outline">
                  Crear protagonista
                </Link>
                <Link to="/stories" className="al-btn al-btn--primary">
                  Nueva historia
                </Link>
              </div>
            }
          />
        ) : (
          <div className="al-grid">
            {stories.slice(0, 6).map((story) => (
              <article key={story.id} className="al-card al-card--interactive">
                <div className="al-card__header">
                  <div>
                    <h3 className="al-card__title">{story.title}</h3>
                    <div className="al-card__sub">
                      {story.protagonistName ? `Protagonista: ${story.protagonistName}` : 'Sin protagonista asignado'}
                    </div>
                  </div>
                  <Badge tone="aqua">{story.language.toUpperCase()}</Badge>
                </div>
                <p className="al-clamp-2" style={{ color: 'var(--text-secondary)', fontSize: 'var(--text-sm)' }}>
                  {story.premise || 'Sin premisa definida todavía.'}
                </p>
                <div className="al-row">
                  {story.tone && <Badge tone="azure">{story.tone}</Badge>}
                  {story.visualStyle && <Badge tone="gold">{story.visualStyle}</Badge>}
                  <Badge>{story.chapterCount} cap.</Badge>
                </div>
                <div className="al-card__footer">
                  <Link to={`/stories/${story.id}`} className="al-btn al-btn--outline al-btn--sm">
                    Abrir resumen
                  </Link>
                  <Link to={`/stories/${story.id}/manage`} className="al-btn al-btn--ghost al-btn--sm">
                    <ShieldAlert size={14} />
                    Gestionar
                  </Link>
                </div>
              </article>
            ))}
          </div>
        )}
      </section>
    </>
  );
}
