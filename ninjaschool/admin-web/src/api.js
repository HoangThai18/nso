// Tiny typed-ish API wrapper. Token lives in localStorage and is sent via X-Admin-Token.
// All values from the server are passed through to React components which use {esc}-style
// rendering (React already escapes interpolated text in JSX).

const TOKEN_KEY = 'admin.token';

export const getToken = () => localStorage.getItem(TOKEN_KEY) || '';
export const setToken = (t) => {
  if (t) localStorage.setItem(TOKEN_KEY, t);
  else localStorage.removeItem(TOKEN_KEY);
};

async function request(path, opts = {}) {
  const headers = { 'Content-Type': 'application/json', ...(opts.headers || {}) };
  const tok = getToken();
  if (tok) headers['X-Admin-Token'] = tok;
  const res = await fetch(path, { ...opts, headers });
  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new Error(`${res.status} ${text || res.statusText}`);
  }
  const ct = res.headers.get('content-type') || '';
  return ct.includes('json') ? res.json() : res.text();
}

const json = (body) => ({ method: 'POST', body: JSON.stringify(body) });

export const api = {
  // status
  info: () => request('/api/info'),
  // bots
  bots: () => request('/api/bots'),
  spawnBot: (body) => request('/api/bots', json(body)),
  despawnBot: (id) => request('/api/bots', json({ action: 'despawn', id })),
  clearBots: () => request('/api/bots', json({ action: 'clear' })),
  // players
  players: () => request('/api/players'),
  kick: (name) => request('/api/players/kick', json({ name })),
  message: (name, msg) => request('/api/players/message', json({ name, msg })),
  broadcast: (type, text) => request('/api/players/broadcast', json({ type, text })),
  gift: (name, itemId, quantity) => request('/api/players/gift', json({ name, itemId, quantity })),
  // settings
  saveConfig: (body) => request('/api/config', json(body)),
  // admin actions
  action: (action) => request('/api/admin/action', json({ action })),
  // boss
  bossZones: () => request('/api/boss'),
  spawnBoss: (key, mode) => request('/api/boss', json({ key, mode })),
  // lucky draw
  lucky: (type) => request('/api/lucky', json({ type })),
  // logs
  logs: ({ since, bytes } = {}) => {
    const params = new URLSearchParams();
    if (since != null) params.set('since', String(since));
    if (bytes != null) params.set('bytes', String(bytes));
    const qs = params.toString();
    return request('/api/logs' + (qs ? `?${qs}` : ''));
  },
  // items search
  items: (q, limit = 30) => {
    const params = new URLSearchParams({ q: q || '', limit: String(limit) });
    return request('/api/items?' + params.toString());
  },
};
