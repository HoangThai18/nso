import { api } from '../api.js';
import { usePolling } from '../hooks.js';
import { Icon } from '../Icon.jsx';

const fmtNum = (n) => (typeof n === 'number' ? n.toLocaleString() : String(n));
const shortClass = (fqn) => {
  if (!fqn) return '(none)';
  const i = fqn.lastIndexOf('.');
  return i >= 0 ? fqn.slice(i + 1) : fqn;
};

function StatCard({ icon, label, value, hint, tone }) {
  return (
    <div className="stat-card">
      <div className="stat-row">
        <span className="label">{label}</span>
        <div className={'stat-icon ' + (tone || '')}>
          <Icon name={icon} size={18} />
        </div>
      </div>
      <div className="value">{value}</div>
      {hint && <div className="mut" style={{ fontSize: 12 }}>{hint}</div>}
    </div>
  );
}

export default function Dashboard({ info }) {
  // Prefer the app-level shared info (3s polling) so the dashboard updates in lock-step
  // with sidebar badges; fall back to its own poll if rendered standalone.
  const { data: own, error } = usePolling(api.info, 4000, !info);
  const data = info || own;
  if (error && !data) return <div className="card err">Lỗi: {error.message}</div>;
  if (!data) return <div className="card mut">Đang tải…</div>;

  const memPct = data.memTotalMB ? Math.round((data.memUsedMB / data.memTotalMB) * 100) : 0;
  const serverTone = data.serverStarted ? 'ok' : 'err';
  const serverLabel = data.serverStarted ? `running :${data.serverPort}` : 'stopped';

  return (
    <>
      <div className="grid">
        <StatCard icon="users"      label="Online"      value={fmtNum(data.online)}     tone="ok"   hint={`Server #${data.serverID}`} />
        <StatCard icon="bot"        label="Bots active" value={fmtNum(data.botsActive)} tone={data.botsActive > 0 ? '' : ''} />
        <StatCard icon="memory"     label="Memory"      value={`${data.memUsedMB} MB`}  hint={`${memPct}% of ${data.memTotalMB} MB`} tone={memPct > 80 ? 'warn' : ''} />
        <StatCard icon="zap"        label="EXP rate"    value={`x${data.expRate}`}     tone="warn" />
        <StatCard icon="gift"       label="Drop rate"   value={`x${data.dropRate}`}   tone="warn" />
        <StatCard icon="ticket"     label="Shinwa"      value={data.shinwa ? 'on' : 'off'} tone={data.shinwa ? 'ok' : ''} />
        <StatCard icon="shield"     label="Arena"       value={data.arena  ? 'on' : 'off'} tone={data.arena  ? 'ok' : ''} />
        <StatCard icon="power"      label="Server"      value={serverLabel} tone={serverTone} />
      </div>

      <div className="card mt-18">
        <h3>Runtime</h3>
        <div className="grid tight mt-12">
          <div>
            <div className="mut" style={{ fontSize: 12 }}>Event</div>
            <div style={{ fontSize: 16, fontWeight: 500 }}>{shortClass(data.event)}</div>
          </div>
          <div>
            <div className="mut" style={{ fontSize: 12 }}>Notification</div>
            <div style={{ fontSize: 14 }}>{data.notification || <span className="dim">(empty)</span>}</div>
          </div>
          <div>
            <div className="mut" style={{ fontSize: 12 }}>Versions</div>
            <div style={{ fontSize: 13 }} className="tabular">
              data {data.dataVersion} · item {data.itemVersion} · map {data.mapVersion} · skill {data.skillVersion}
            </div>
          </div>
        </div>
      </div>
    </>
  );
}
