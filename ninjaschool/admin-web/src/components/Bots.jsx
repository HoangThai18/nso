import { api } from '../api.js';
import { usePolling, useForm } from '../hooks.js';
import { useToast } from '../Toast.jsx';
import { Icon } from '../Icon.jsx';

const CLASSES = [
  [0, 'Tân thủ'], [1, 'Kiếm'], [2, 'Tiêu'], [3, 'Kunai'],
  [4, 'Cung'], [5, 'Đao'], [6, 'Quạt'],
];

const GOAL_LABEL = {
  level_up:    'lên cấp',
  buy_gear:    'sắm đồ',
  join_event:  'tham gia event',
  farm_gold:   'farm xu',
  quest:       'làm nhiệm vụ',
};

function fmtAgo(ts) {
  if (!ts) return '';
  const sec = Math.max(0, Math.round((Date.now() - ts) / 1000));
  if (sec < 60)  return sec + 's trước';
  if (sec < 3600) return Math.round(sec / 60) + 'p trước';
  return Math.round(sec / 3600) + 'h trước';
}

export default function Bots() {
  const { show } = useToast();
  const { data, refresh } = usePolling(api.bots, 2000);
  const bots = data ?? [];
  const { state, setField } = useForm({
    name: 'AutoBot', level: 1, classId: 1, mapId: 22, zoneId: 0,
    x: 228, y: 192, count: 1,
  });

  const spawn = async () => {
    try {
      const r = await api.spawnBot({
        name: state.name, level: +state.level, classId: +state.classId,
        mapId: +state.mapId, zoneId: +state.zoneId,
        x: +state.x, y: +state.y, count: +state.count,
      });
      show(`Đã spawn ${r.spawned} bot`, 'ok');
      refresh();
    } catch (e) { show('Spawn: ' + e.message, 'err'); }
  };

  const despawn = async (id) => {
    try { await api.despawnBot(id); show('Đã gỡ bot', 'ok'); refresh(); }
    catch (e) { show(e.message, 'err'); }
  };

  const clearAll = async () => {
    if (!confirm('Xoá tất cả bot khỏi memory? (DB row vẫn giữ, sẽ rehydrate sau restart)')) return;
    try { const r = await api.clearBots(); show(`Đã gỡ ${r.removed} bot`, 'ok'); refresh(); }
    catch (e) { show(e.message, 'err'); }
  };

  return (
    <>
      <div className="card">
        <h3>Spawn AutoPlayer (tài khoản DB thật)</h3>
        <div className="row mt-12">
          <label>Tên<input value={state.name} onChange={setField('name')} /></label>
          <label>Level<input type="number" min="1" max="160" value={state.level} onChange={setField('level')} /></label>
          <label>Class
            <select value={state.classId} onChange={setField('classId')}>
              {CLASSES.map(([id, lbl]) => <option key={id} value={id}>{id} – {lbl}</option>)}
            </select>
          </label>
          <label>Map ID<input type="number" min="0" value={state.mapId} onChange={setField('mapId')} /></label>
          <label>Zone<input type="number" min="0" value={state.zoneId} onChange={setField('zoneId')} title="Zone của map (xem ở góc trên trái khi vào game)" /></label>
          <label>X<input type="number" value={state.x} onChange={setField('x')} /></label>
          <label>Y<input type="number" value={state.y} onChange={setField('y')} /></label>
          <label>Số lượng<input type="number" min="1" max="50" value={state.count} onChange={setField('count')} /></label>
          <button className="primary" onClick={spawn}>
            <Icon name="plus" size={14} /> Spawn
          </button>
        </div>
        <div className="dim mt-8" style={{ fontSize: 12 }}>
          Mỗi bot là 1 row trong <code>users</code> + <code>players</code> (prefix <code>__bot_</code>),
          tự làm nhiệm vụ + farm + đập đồ + mua phụ kiện + tham gia event nếu có.
          LLM planner (DeepSeek) gọi mỗi 60s/bot để chọn mục tiêu chiến lược.
        </div>
      </div>

      <div className="toolbar mt-18">
        <span className="pill">
          <span className="dot-badge live" />
          {bots.length} bot đang hoạt động
        </span>
        <button className="danger" onClick={clearAll} disabled={!bots.length}>
          <Icon name="trash" size={14} /> Xoá tất cả
        </button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>ID</th><th>Tên</th><th>Lv</th><th>Class</th>
              <th>Map / Zone</th><th>HP</th><th>Xu</th>
              <th>Goal</th><th>Đang làm</th><th />
            </tr>
          </thead>
          <tbody>
            {bots.length === 0 && (
              <tr><td colSpan={10} className="empty">Chưa có bot. Spawn bot ở form trên.</td></tr>
            )}
            {bots.map((b) => (
              <tr key={b.id}>
                <td className="dim">{b.id}</td>
                <td style={{ fontWeight: 500 }}>{b.name}</td>
                <td>{b.level}</td>
                <td>{b.classId}</td>
                <td className="tabular">{b.mapId}{b.zoneId != null && b.zoneId >= 0 ? ` / ${b.zoneId}` : ''}</td>
                <td>
                  {b.isDead
                    ? <span className="pill err">dead</span>
                    : <span className="tabular">{b.hp.toLocaleString()}/{b.maxHP.toLocaleString()}</span>}
                </td>
                <td className="tabular">{(b.xu || 0).toLocaleString()}</td>
                <td>
                  {b.goal
                    ? <span className="pill" title={b.goalReason || ''}>{GOAL_LABEL[b.goal] || b.goal}</span>
                    : <span className="dim">—</span>}
                </td>
                <td style={{ maxWidth: 360 }}>
                  <div style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                    {b.lastAction || '—'}
                  </div>
                  <div className="dim" style={{ fontSize: 11 }}>{fmtAgo(b.lastActionAt)}</div>
                </td>
                <td>
                  <button className="ghost icon-btn" onClick={() => despawn(b.id)} title="Gỡ bot">
                    <Icon name="x" size={16} />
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
