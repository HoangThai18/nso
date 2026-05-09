import { useState } from 'react';
import { ToastProvider } from './Toast.jsx';
import { Icon } from './Icon.jsx';
import { getToken, setToken, api } from './api.js';
import { useHashRoute, usePolling } from './hooks.js';
import Dashboard from './components/Dashboard.jsx';
import Bots from './components/Bots.jsx';
import Manage from './components/Manage.jsx';
import Rates from './components/Rates.jsx';
import Boss from './components/Boss.jsx';
import Players from './components/Players.jsx';
import Events from './components/Events.jsx';
import Logs from './components/Logs.jsx';

const TABS = [
  { id: 'dashboard', label: 'Dashboard',  icon: 'layout',     subtitle: 'Tổng quan máy chủ',                 Comp: Dashboard },
  { id: 'manage',    label: 'Quản lý',    icon: 'shield',     subtitle: 'Lưu / restart / bảo trì',            Comp: Manage },
  { id: 'rates',     label: 'Tỷ lệ',      icon: 'trendingUp', subtitle: 'EXP, drop, đập đồ, chiết khấu',     Comp: Rates },
  { id: 'boss',      label: 'Boss',       icon: 'sword',      subtitle: 'Spawn boss theo khu',                Comp: Boss },
  { id: 'players',   label: 'Người chơi', icon: 'users',      subtitle: 'Kick, gửi tin, broadcast, gửi đồ',   Comp: Players,
    badge: (info) => info?.online },
  { id: 'events',    label: 'Sự kiện',    icon: 'calendar',   subtitle: 'Toggles, lucky draw, notification',  Comp: Events },
  { id: 'bots',      label: 'Bots',       icon: 'bot',        subtitle: 'Spawn farming / questing ninja',     Comp: Bots,
    badge: (info) => info?.botsActive },
  { id: 'logs',      label: 'Logs',       icon: 'fileText',   subtitle: 'Tail logs/nso.log live',             Comp: Logs },
];

const DEFAULT_TAB = 'dashboard';
const VALID_IDS = new Set(TABS.map((t) => t.id));

export default function App() {
  const [route, setRoute] = useHashRoute(DEFAULT_TAB);
  const active = VALID_IDS.has(route) ? route : DEFAULT_TAB;
  const [sidebarOpen, setSidebarOpen] = useState(false);
  // Shared, app-wide poll so the sidebar badges stay in sync with the server in realtime.
  const { data: info } = usePolling(api.info, 3000);
  const tab = TABS.find((t) => t.id === active) ?? TABS[0];
  const Comp = tab.Comp;

  const onTokenClick = () => {
    const t = prompt('X-Admin-Token (rỗng = không xác thực)', getToken());
    if (t !== null) setToken(t);
  };

  return (
    <ToastProvider>
      <div className="app">
        <aside className={'sidebar' + (sidebarOpen ? ' open' : '')}>
          <div className="brand">
            <div className="dot">N</div>
            <span>Ninja School</span>
          </div>
          {TABS.map((t) => {
            const badgeVal = t.badge?.(info);
            return (
              <button
                key={t.id}
                className={'nav-item' + (active === t.id ? ' active' : '')}
                onClick={() => { setRoute(t.id); setSidebarOpen(false); }}
              >
                <Icon name={t.icon} size={18} />
                <span style={{ flex: 1 }}>{t.label}</span>
                {badgeVal != null && badgeVal !== 0 && (
                  <span className="nav-badge">{badgeVal}</span>
                )}
              </button>
            );
          })}
          <div className="footer">
            <ServerStatus info={info} />
          </div>
        </aside>

        <div className="main">
          <header className="topbar">
            <div>
              <h2>{tab.label}</h2>
              <div className="subtitle">{tab.subtitle}</div>
            </div>
            <span className="spacer" />
            <button className="ghost" onClick={onTokenClick} title="Set X-Admin-Token">
              <Icon name="key" size={16} /> Token
            </button>
          </header>
          <div className="page">
            <Comp info={info} />
          </div>
        </div>
      </div>
    </ToastProvider>
  );
}

function ServerStatus({ info }) {
  const live = !!info?.serverStarted;
  return (
    <div style={{ display: 'flex', alignItems: 'center', gap: 8, padding: '8px 4px' }}>
      <span className={'dot-badge ' + (live ? 'live' : '')} />
      <div style={{ fontSize: 11, lineHeight: 1.3 }}>
        <div className={live ? 'ok' : 'err'} style={{ fontWeight: 600 }}>
          {live ? 'running' : 'offline'}
        </div>
        <div className="dim">
          {info ? `:${info.serverPort} · ${info.online} online` : '—'}
        </div>
      </div>
    </div>
  );
}
