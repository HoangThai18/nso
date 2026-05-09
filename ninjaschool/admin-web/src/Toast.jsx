import { createContext, useCallback, useContext, useState } from 'react';
import { Icon } from './Icon.jsx';

const ToastCtx = createContext({ show: () => {} });

const KIND_ICON = { ok: 'shield', err: 'x', warn: 'flame' };

export function ToastProvider({ children }) {
  const [items, setItems] = useState([]);

  const show = useCallback((msg, kind = '') => {
    const id = Math.random().toString(36).slice(2);
    setItems((arr) => [...arr, { id, msg, kind }]);
    setTimeout(() => setItems((arr) => arr.filter((x) => x.id !== id)), 3500);
  }, []);

  return (
    <ToastCtx.Provider value={{ show }}>
      {children}
      <div style={{ position: 'fixed', right: 20, bottom: 20, display: 'flex', flexDirection: 'column', gap: 10, zIndex: 99 }}>
        {items.map((t) => (
          <div key={t.id} className={'toast ' + (t.kind || '')}>
            {t.kind && <Icon name={KIND_ICON[t.kind] || 'message'} size={16} />}
            <span>{t.msg}</span>
          </div>
        ))}
      </div>
    </ToastCtx.Provider>
  );
}

export const useToast = () => useContext(ToastCtx);
