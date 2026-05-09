import { useState } from 'react';
import { api } from '../api.js';
import { usePolling } from '../hooks.js';
import { useToast } from '../Toast.jsx';
import { Icon } from '../Icon.jsx';

export default function Boss() {
  const { show } = useToast();
  const { data, error } = usePolling(api.bossZones, 0);
  const zones = data ?? [];
  const [busy, setBusy] = useState(null);

  const spawn = (key, mode, label) => async () => {
    setBusy(key + mode);
    try {
      const r = await api.spawnBoss(key, mode);
      if (r.ok) show(`${label} – ${mode === 'all' ? 'tất cả' : 'ngẫu nhiên'} ✓`, 'ok');
      else show(label + ': ' + (r.err || 'failed'), 'err');
    } catch (e) { show(label + ': ' + e.message, 'err'); }
    finally { setBusy(null); }
  };

  if (error) return <div className="card err">Lỗi: {error.message}</div>;
  if (!data) return <div className="card mut">Đang tải khu vực boss…</div>;

  return (
    <div className="grid">
      {zones.map((z) => (
        <div className="card hoverable" key={z.key}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 16 }}>
            <div className="stat-icon err">
              <Icon name="sword" size={18} />
            </div>
            <div style={{ fontWeight: 600 }}>{z.label}</div>
          </div>
          <div className="row">
            <button
              className="primary"
              disabled={busy === z.key + 'all'}
              onClick={spawn(z.key, 'all', z.label)}
            >
              <Icon name="zap" size={14} />
              {busy === z.key + 'all' ? '…' : 'Tất cả'}
            </button>
            <button
              disabled={busy === z.key + 'random'}
              onClick={spawn(z.key, 'random', z.label)}
            >
              <Icon name="refresh" size={14} />
              {busy === z.key + 'random' ? '…' : 'Ngẫu nhiên'}
            </button>
          </div>
        </div>
      ))}
    </div>
  );
}
