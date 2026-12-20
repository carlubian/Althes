import React, { createContext, useCallback, useContext, useState } from 'react';
import { createPortal } from 'react-dom';
import { X } from 'lucide-react';

// ==========================================
// Toast notification system
// ==========================================

export type ToastTone = 'info' | 'success' | 'gold' | 'error';

interface ToastItem {
  id: number;
  message: string;
  tone: ToastTone;
}

interface ToastContextValue {
  notify: (message: string, tone?: ToastTone) => void;
}

const ToastContext = createContext<ToastContextValue>({ notify: () => {} });

export function ToastProvider({ children }: { children: React.ReactNode }) {
  const [toasts, setToasts] = useState<ToastItem[]>([]);

  const notify = useCallback((message: string, tone: ToastTone = 'info') => {
    const id = Date.now() + Math.random();
    setToasts((prev) => [...prev, { id, message, tone }]);
    window.setTimeout(() => {
      setToasts((prev) => prev.filter((t) => t.id !== id));
    }, 4200);
  }, []);

  const dismiss = (id: number) => setToasts((prev) => prev.filter((t) => t.id !== id));

  return (
    <ToastContext.Provider value={{ notify }}>
      {children}
      <div className="al-toasts" aria-live="polite">
        {toasts.map((t) => (
          <div key={t.id} className={`al-toast al-toast--${t.tone}`}>
            <span>{t.message}</span>
            <button type="button" className="al-icon-btn" onClick={() => dismiss(t.id)} aria-label="Cerrar aviso">
              <X size={15} />
            </button>
          </div>
        ))}
      </div>
    </ToastContext.Provider>
  );
}

export function useToast() {
  return useContext(ToastContext);
}

// ==========================================
// Reusable Armali-styled primitives
// ==========================================

export function Badge({
  children,
  tone = 'neutral',
}: {
  children: React.ReactNode;
  tone?: 'neutral' | 'aqua' | 'gold' | 'azure' | 'sea' | 'danger';
}) {
  const cls = tone === 'neutral' ? 'al-badge' : `al-badge al-badge--${tone}`;
  return <span className={cls}>{children}</span>;
}

export function SwitchField({
  label,
  hint,
  checked,
  onChange,
}: {
  label: string;
  hint?: string;
  checked: boolean;
  onChange: (next: boolean) => void;
}) {
  return (
    <div className="al-switch-row">
      <div>
        <div className="al-field__label">{label}</div>
        {hint && <div className="al-field__hint">{hint}</div>}
      </div>
      <button
        type="button"
        role="switch"
        aria-checked={checked}
        className="al-switch"
        onClick={() => onChange(!checked)}
      >
        <span className="al-switch__thumb" />
      </button>
    </div>
  );
}

export function Dialog({
  open,
  title,
  eyebrow,
  wide = false,
  onClose,
  footer,
  children,
}: {
  open: boolean;
  title: string;
  eyebrow?: string;
  wide?: boolean;
  onClose: () => void;
  footer?: React.ReactNode;
  children: React.ReactNode;
}) {
  if (!open) return null;
  return createPortal(
    <div className="al-dialog-backdrop" onMouseDown={(e) => e.target === e.currentTarget && onClose()}>
      <div className={`al-dialog ${wide ? 'al-dialog--wide' : ''}`} role="dialog" aria-modal="true">
        <div className="al-dialog__header">
          <div>
            {eyebrow && <div className="eyebrow">{eyebrow}</div>}
            <h2 style={{ fontSize: 'var(--text-xl)', marginTop: eyebrow ? 2 : 0 }}>{title}</h2>
          </div>
          <button type="button" className="al-icon-btn" onClick={onClose} aria-label="Cerrar">
            <X size={18} />
          </button>
        </div>
        <div className="al-dialog__body">{children}</div>
        {footer && <div className="al-dialog__footer">{footer}</div>}
      </div>
    </div>,
    document.body,
  );
}

export function EmptyState({
  icon,
  title,
  description,
  action,
}: {
  icon: React.ReactNode;
  title: string;
  description: string;
  action?: React.ReactNode;
}) {
  return (
    <div className="al-empty">
      <div style={{ color: 'var(--accent)' }}>{icon}</div>
      <h3 style={{ fontSize: 'var(--text-xl)' }}>{title}</h3>
      <p style={{ maxWidth: 440, fontSize: 'var(--text-sm)' }}>{description}</p>
      {action && <div style={{ marginTop: 8 }}>{action}</div>}
    </div>
  );
}

export function getInitials(name: string): string {
  const parts = name.trim().split(/\s+/).filter(Boolean);
  if (parts.length === 0) return '?';
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
  return (parts[0][0] + parts[1][0]).toUpperCase();
}
