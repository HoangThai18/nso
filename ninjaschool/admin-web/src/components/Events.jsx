import { useEffect, useState } from 'react';
import { api } from '../api.js';
import { useToast } from '../Toast.jsx';
import { Icon } from '../Icon.jsx';

export default function Events() {
  const { show } = useToast();
  const [info, setInfo] = useState(null);
  const [noti, setNoti] = useState('');

  const reload = async () => {
    try {
      const d = await api.info();
      setInfo(d);
      setNoti(d.notification || '');
    } catch (e) { show(e.message, 'err'); }
  };
  useEffect(() => { reload(); }, []);

  if (!info) return <div className="card mut">Đang tải…</div>;

  const toggle = (key) => async (e) => {
    try {
      await api.saveConfig({ [key]: e.target.checked });
      show(`${key} = ${e.target.checked ? 'on' : 'off'}`, 'ok');
      reload();
    } catch (err) { show(err.message, 'err'); }
  };

  const saveNoti = async () => {
    try {
      await api.saveConfig({ notification: noti });
      show('Đã lưu thông báo', 'ok');
    } catch (e) { show(e.message, 'err'); }
  };

  const lucky = (type) => async () => {
    try {
      await api.lucky(type);
      show('LuckyDraw ' + type + ' đã chạy', 'ok');
    } catch (e) { show(e.message, 'err'); }
  };

  return (
    <>
      <div className="grid">
        <div className="card">
          <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 14 }}>
            <div className="stat-icon"><Icon name="settings" size={18} /></div>
            <h3 style={{ margin: 0, fontSize: 14, color: 'var(--fg)' }}>Bật / tắt tính năng</h3>
          </div>
          <Toggle defaultChecked={info.shinwa} onChange={toggle('shinwa')} label="Shinwa (giao dịch)" />
          <Toggle defaultChecked={info.arena}  onChange={toggle('arena')}  label="Lôi đài (Arena)" />
        </div>

        <div className="card">
          <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 14 }}>
            <div className="stat-icon warn"><Icon name="ticket" size={18} /></div>
            <h3 style={{ margin: 0, fontSize: 14, color: 'var(--fg)' }}>Vòng quay may mắn</h3>
          </div>
          <div className="row">
            <button className="primary" onClick={lucky('normal')}>
              <Icon name="play" size={14} /> Quay thường
            </button>
            <button onClick={lucky('vip')}>
              <Icon name="play" size={14} /> Quay VIP
            </button>
          </div>
          <p className="mt-12" style={{ fontSize: 12 }}>Trigger LuckyDrawManager.run()</p>
        </div>

        <div className="card" style={{ gridColumn: '1 / -1' }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 14 }}>
            <div className="stat-icon ok"><Icon name="megaphone" size={18} /></div>
            <h3 style={{ margin: 0, fontSize: 14, color: 'var(--fg)' }}>Thông báo (server.notification)</h3>
          </div>
          <div className="row">
            <input
              className="flex-1"
              value={noti}
              onChange={(e) => setNoti(e.target.value)}
              placeholder="Banner hiển thị khi client mới đăng nhập"
            />
            <button className="primary" onClick={saveNoti}>
              <Icon name="save" size={14} /> Lưu
            </button>
          </div>
        </div>
      </div>

      <div className="card mt-18">
        <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 14 }}>
          <div className="stat-icon"><Icon name="cpu" size={18} /></div>
          <h3 style={{ margin: 0, fontSize: 14, color: 'var(--fg)' }}>Runtime info</h3>
        </div>
        <div className="grid tight">
          <KV k="Event class" v={info.event || '(none)'} />
          <KV k="Server ID"   v={info.serverID} />
          <KV k="Server port" v={info.serverPort} />
          <KV k="Data version"  v={info.dataVersion} />
          <KV k="Item version"  v={info.itemVersion} />
          <KV k="Map version"   v={info.mapVersion} />
          <KV k="Skill version" v={info.skillVersion} />
        </div>
      </div>
    </>
  );
}

function KV({ k, v }) {
  return (
    <div>
      <div className="mut" style={{ fontSize: 11, textTransform: 'uppercase', letterSpacing: 0.04, marginBottom: 4 }}>{k}</div>
      <div style={{ fontWeight: 500 }} className="tabular">{String(v)}</div>
    </div>
  );
}

function Toggle({ defaultChecked, onChange, label }) {
  return (
    <label style={{
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'space-between',
      padding: '10px 0',
      borderBottom: '1px solid var(--border)',
      cursor: 'pointer',
    }}>
      <span>{label}</span>
      <input
        type="checkbox"
        defaultChecked={defaultChecked}
        onChange={onChange}
        style={{ width: 'auto', accentColor: 'var(--accent)' }}
      />
    </label>
  );
}
