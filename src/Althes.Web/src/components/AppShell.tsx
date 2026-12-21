import React, { useEffect, useState } from 'react';
import { NavLink, Outlet, useLocation } from 'react-router-dom';
import { BookOpen, Compass, Feather, Home, MapPin, Users } from 'lucide-react';
import { api } from '../api/client';
import type { SystemHealth } from '../api/types';

interface ShellContextValue {
  health: SystemHealth | null;
  refreshHealth: () => Promise<void>;
}

export const ShellContext = React.createContext<ShellContextValue>({
  health: null,
  refreshHealth: async () => {},
});

export function AppShell() {
  const [health, setHealth] = useState<SystemHealth | null>(null);
  const location = useLocation();

  const refreshHealth = async () => {
    try {
      const h = await api.getHealth();
      setHealth(h);
    } catch {
      setHealth(null);
    }
  };

  useEffect(() => {
    void refreshHealth();
  }, [location.pathname]);

  const pageMeta = (() => {
    const p = location.pathname;
    if (p.startsWith('/library/characters')) return { eyebrow: 'BIBLIOTECA', title: 'Personajes' };
    if (p.startsWith('/library/locations')) return { eyebrow: 'BIBLIOTECA', title: 'Localizaciones' };
    if (p.includes('/play')) return { eyebrow: 'SESIÓN INTERACTIVA', title: 'Jugar capítulo' };
    if (p.includes('/manage')) return { eyebrow: 'INSPECTOR DE HISTORIA', title: 'Gestionar historia' };
    if (p.startsWith('/stories/')) return { eyebrow: 'HISTORIA', title: 'Resumen de historia' };
    if (p.startsWith('/stories')) return { eyebrow: 'NARRATIVA', title: 'Historias' };
    return { eyebrow: 'PANEL PRINCIPAL', title: 'Inicio' };
  })();

  return (
    <ShellContext.Provider value={{ health, refreshHealth }}>
      <div className="al-shell">
        <aside className="al-sidebar">
          <div className="al-brand">
            <span className="al-brand__mark">
              <Feather size={20} />
            </span>
            <div>
              <div className="al-brand__name">Althes</div>
              <div className="al-brand__sub">Historias interactivas</div>
            </div>
          </div>

          <nav className="al-nav-section" aria-label="Navegación principal">
            <div className="eyebrow al-nav-section__label">Espacio</div>
            <NavLink to="/" end className={({ isActive }) => `al-nav__item ${isActive ? 'is-active' : ''}`}>
              <Home size={18} />
              <span className="al-nav__label">Inicio</span>
            </NavLink>
            <NavLink to="/stories" className={({ isActive }) => `al-nav__item ${isActive ? 'is-active' : ''}`}>
              <BookOpen size={18} />
              <span className="al-nav__label">Historias</span>
              {health && <span className="al-nav__count">{health.storyCount}</span>}
            </NavLink>
          </nav>

          <nav className="al-nav-section" aria-label="Biblioteca reutilizable">
            <div className="eyebrow al-nav-section__label">Biblioteca</div>
            <NavLink
              to="/library/characters"
              className={({ isActive }) => `al-nav__item ${isActive ? 'is-active' : ''}`}
            >
              <Users size={18} />
              <span className="al-nav__label">Personajes</span>
              {health && <span className="al-nav__count">{health.characterCount}</span>}
            </NavLink>
            <NavLink
              to="/library/locations"
              className={({ isActive }) => `al-nav__item ${isActive ? 'is-active' : ''}`}
            >
              <MapPin size={18} />
              <span className="al-nav__label">Localizaciones</span>
              {health && <span className="al-nav__count">{health.locationCount}</span>}
            </NavLink>
          </nav>

          <div className="al-sidebar__foot">
            <div className="al-status-row">
              <span className={`al-status-dot ${health?.llmReachable ? 'al-status-dot--ok' : 'al-status-dot--warn'}`} />
              <span>{health?.llmReachable ? 'Motor local conectado' : 'Motor local sin conexión'}</span>
            </div>
            <div className="al-status-meta" title={health?.defaultModel ?? ''}>
              {health ? `${health.llmProvider} · ${health.defaultModel}` : 'Comprobando API...'}
            </div>
            <div className="al-status-row" style={{ marginTop: 4 }}>
              <span className={`al-status-dot ${health?.comfyUiReachable ? 'al-status-dot--ok' : 'al-status-dot--warn'}`} />
              <span>{health?.comfyUiReachable ? 'ComfyUI conectado' : 'ComfyUI sin conexión'}</span>
            </div>
            <div className="al-status-meta" style={{ display: 'flex', alignItems: 'center', gap: 5 }}>
              <Compass size={12} />
              <span>
                {!health
                  ? 'Comprobando SQLite...'
                  : health.databaseStatus === 'ready'
                    ? 'SQLite activo'
                    : 'SQLite desconectado'}
              </span>
            </div>
          </div>
        </aside>

        <div className="al-main">
          <header className="al-topbar">
            <div className="al-topbar__title">
              <div className="eyebrow">{pageMeta.eyebrow}</div>
              <h1>{pageMeta.title}</h1>
            </div>
            <div className="al-topbar__actions">
              <span className="al-badge al-badge--aqua">Milestone 2</span>
            </div>
          </header>

          <main className="al-content">
            <div className="al-page">
              <Outlet />
            </div>
          </main>
        </div>
      </div>
    </ShellContext.Provider>
  );
}
