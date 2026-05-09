import { useState } from 'react';
import { api } from '../api.js';
import { useToast } from '../Toast.jsx';
import { Icon } from '../Icon.jsx';

const ACTIONS = [
  { id: 'shinwa',    icon: 'save',     label: 'Lưu Shinwa',                 desc: 'Persist toàn bộ giao dịch shinwa (StallManager.save)' },
  { id: 'clan',      icon: 'shield',   label: 'Lưu dữ liệu gia tộc',        desc: 'Update mọi Clan vào DB' },
  { id: 'player',    icon: 'users',    label: 'Lưu dữ liệu người chơi',     desc: 'Save Char + clone + user của tất cả người online' },
  { id: 'rank',      icon: 'trendingUp', label: 'Làm mới TOP',              desc: 'Save chars rồi gọi Ranked.refresh()' },
  { id: 'restartDB', icon: 'database', label: 'Restart DB',                  desc: 'Shutdown + start lại HikariCP pool', confirm: true },
  { id: 'stop',      icon: 'power',    label: 'Bảo trì (tắt server)',        desc: 'Save toàn bộ rồi exit JVM',           confirm: true, danger: true },
];

export default function Manage() {
  const { show } = useToast();
  const [running, setRunning] = useState(null);

  const run = async (act) => {
    if (act.confirm && !confirm(`${act.label}\n\n${act.desc}\n\nThực hiện?`)) return;
    setRunning(act.id);
    try {
      const r = await api.action(act.id);
      if (r.ok) show(r.msg || act.label, 'ok');
      else show(act.label + ': ' + (r.err || 'failed'), 'err');
    } catch (e) {
      show(act.label + ': ' + e.message, 'err');
    } finally {
      setRunning(null);
    }
  };

  return (
    <div className="grid">
      {ACTIONS.map((a) => (
        <div className="card hoverable" key={a.id}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 8 }}>
            <div className={'stat-icon ' + (a.danger ? 'err' : '')}>
              <Icon name={a.icon} size={18} />
            </div>
            <div style={{ fontWeight: 600 }}>{a.label}</div>
          </div>
          <p style={{ marginBottom: 14, minHeight: 36 }}>{a.desc}</p>
          <button
            className={a.danger ? 'danger' : 'primary'}
            onClick={() => run(a)}
            disabled={running === a.id}
          >
            {running === a.id ? (
              <>
                <Icon name="refresh" size={14} /> Đang chạy…
              </>
            ) : (
              <>
                <Icon name={a.icon} size={14} /> Thực hiện
              </>
            )}
          </button>
        </div>
      ))}
    </div>
  );
}
