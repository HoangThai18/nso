import { useEffect, useMemo, useState } from 'react';
import { api } from '../api.js';
import { usePolling, useDebounced } from '../hooks.js';
import { useToast } from '../Toast.jsx';
import { Icon } from '../Icon.jsx';

export default function Players() {
  const { show } = useToast();
  const { data, refresh } = usePolling(api.players, 5000);
  const players = data ?? [];
  const [filter, setFilter] = useState('');
  const [target, setTarget] = useState('');
  const [msg, setMsg] = useState('');
  const [bcastType, setBcastType] = useState('chat');
  const [bcastText, setBcastText] = useState('');

  const visible = useMemo(() => {
    const f = filter.toLowerCase();
    return f ? players.filter((p) => (p.name || '').toLowerCase().includes(f)) : players;
  }, [filter, players]);

  const wrap = (label, fn) => async () => {
    try {
      const r = await fn();
      if (r && r.ok === false) show(label + ': ' + (r.err || 'failed'), 'err');
      else show(label + ' ✓', 'ok');
      refresh();
    } catch (e) { show(label + ': ' + e.message, 'err'); }
  };

  return (
    <>
      <div className="card">
        <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 14 }}>
          <div className="stat-icon"><Icon name="userX" size={18} /></div>
          <h3 style={{ margin: 0, fontSize: 14, color: 'var(--fg)' }}>Tác động một người chơi</h3>
        </div>
        <div className="row">
          <label className="flex-1">
            Tên
            <input value={target} onChange={(e) => setTarget(e.target.value)} placeholder="Tên nhân vật" />
          </label>
          <label className="flex-1">
            Tin nhắn
            <input value={msg} onChange={(e) => setMsg(e.target.value)} placeholder="Nội dung serverMessage" />
          </label>
        </div>
        <div className="row mt-12">
          <button className="danger" disabled={!target} onClick={wrap('Kick', () => api.kick(target))}>
            <Icon name="userX" size={14} /> Kick
          </button>
          <button className="primary" disabled={!target || !msg} onClick={wrap('Gửi tin', () => api.message(target, msg))}>
            <Icon name="send" size={14} /> Gửi tin
          </button>
          <GiftItemForm name={target} disabled={!target} onSent={refresh} />
        </div>
      </div>

      <div className="card mt-18">
        <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 14 }}>
          <div className="stat-icon warn"><Icon name="megaphone" size={18} /></div>
          <h3 style={{ margin: 0, fontSize: 14, color: 'var(--fg)' }}>Phát toàn server</h3>
        </div>
        <div className="row">
          <label>Kiểu
            <select value={bcastType} onChange={(e) => setBcastType(e.target.value)}>
              <option value="chat">Chat hệ thống</option>
              <option value="popup">Popup serverMessage</option>
            </select>
          </label>
          <label className="flex-1">
            Nội dung
            <input value={bcastText} onChange={(e) => setBcastText(e.target.value)} placeholder="Tin nhắn cho mọi người chơi" />
          </label>
          <button
            className="primary"
            disabled={!bcastText}
            onClick={wrap(bcastType === 'chat' ? 'Chat HT' : 'Popup', () => api.broadcast(bcastType, bcastText))}
          >
            <Icon name="megaphone" size={14} /> Phát
          </button>
        </div>
      </div>

      <div className="toolbar mt-18">
        <span className="pill">
          <span className="dot-badge live" />
          {players.length} người chơi online
        </span>
        <div style={{ position: 'relative' }}>
          <Icon name="search" size={14} style={{ position: 'absolute', left: 10, top: '50%', transform: 'translateY(-50%)', color: 'var(--fg-dim)' }} />
          <input
            value={filter}
            onChange={(e) => setFilter(e.target.value)}
            placeholder="Lọc theo tên…"
            style={{ minWidth: 240, paddingLeft: 32 }}
          />
        </div>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr><th>ID</th><th>Tên</th><th>Lv</th><th>Class</th><th>Map</th><th>HP</th><th>Loại</th><th /></tr>
          </thead>
          <tbody>
            {visible.length === 0 && (
              <tr><td colSpan={8} className="empty">Không có người chơi nào online</td></tr>
            )}
            {visible.map((p) => (
              <tr key={p.id}>
                <td className="dim">{p.id}</td>
                <td style={{ fontWeight: 500 }}>{p.name}</td>
                <td>{p.level}</td>
                <td>{p.classId}</td>
                <td>{p.mapId}</td>
                <td className="tabular">{p.hp?.toLocaleString?.() ?? p.hp}</td>
                <td>{p.isBot ? <span className="pill warn">bot</span> : <span className="pill ok">player</span>}</td>
                <td>
                  <button className="ghost icon-btn" onClick={() => setTarget(p.name)} title="Chọn làm mục tiêu">
                    <Icon name="send" size={14} />
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}

function GiftItemForm({ name, disabled, onSent }) {
  const { show } = useToast();
  const [open, setOpen] = useState(false);
  const [q, setQ] = useState('');
  const debouncedQ = useDebounced(q, 250);
  const [items, setItems] = useState([]);
  const [picked, setPicked] = useState(null);
  const [qty, setQty] = useState(1);

  useEffect(() => {
    if (!open) return;
    api.items(debouncedQ).then(setItems).catch(() => setItems([]));
  }, [debouncedQ, open]);

  const send = async () => {
    if (!picked) return;
    try {
      const r = await api.gift(name, picked.id, +qty);
      if (r.ok) {
        show(`Gửi "${r.itemName}" x${qty} → ${name}`, 'ok');
        setOpen(false); setPicked(null); setQty(1); onSent && onSent();
      } else show('Gift: ' + (r.err || 'failed'), 'err');
    } catch (e) { show('Gift: ' + e.message, 'err'); }
  };

  return (
    <>
      <button disabled={disabled} onClick={() => setOpen((v) => !v)}>
        <Icon name="gift" size={14} /> Gửi đồ
      </button>
      {open && (
        <div className="card" style={{ flexBasis: '100%', marginTop: 12 }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 14 }}>
            <div className="stat-icon ok"><Icon name="gift" size={18} /></div>
            <h3 style={{ margin: 0, fontSize: 14, color: 'var(--fg)' }}>Gửi đồ cho {name || '?'}</h3>
            <span className="spacer" style={{ flex: 1 }} />
            <button className="ghost icon-btn" onClick={() => setOpen(false)}><Icon name="x" size={16} /></button>
          </div>
          <div className="row">
            <label className="flex-1">
              Tìm item (tên hoặc ID)
              <div style={{ position: 'relative' }}>
                <Icon name="search" size={14} style={{ position: 'absolute', left: 10, top: '50%', transform: 'translateY(-50%)', color: 'var(--fg-dim)' }} />
                <input value={q} onChange={(e) => setQ(e.target.value)} placeholder="vd: bình hp, 39" style={{ paddingLeft: 32 }} />
              </div>
            </label>
            <label>
              Số lượng
              <input type="number" min="1" max="9999" value={qty} onChange={(e) => setQty(e.target.value)} style={{ width: 100 }} />
            </label>
            <button className="primary" disabled={!picked} onClick={send}>
              <Icon name="send" size={14} /> Gửi
            </button>
          </div>
          {picked && (
            <div className="mut mt-12" style={{ fontSize: 12 }}>
              Đã chọn: <span className="pill ok">{picked.id}</span> {picked.name}
            </div>
          )}
          <div className="table-wrap mt-12" style={{ maxHeight: 260, overflow: 'auto' }}>
            <table>
              <thead><tr><th>ID</th><th>Tên</th><th>Type</th><th>Lv</th><th /></tr></thead>
              <tbody>
                {items.length === 0 && (
                  <tr><td colSpan={5} className="empty">Gõ để tìm item</td></tr>
                )}
                {items.map((it) => (
                  <tr key={it.id}>
                    <td className="dim">{it.id}</td>
                    <td>{it.name}</td>
                    <td>{it.type}</td>
                    <td>{it.level}</td>
                    <td>
                      <button className="ghost icon-btn" onClick={() => setPicked(it)} title="Chọn">
                        <Icon name="plus" size={14} />
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </>
  );
}
