import { useEffect, useRef, useState } from 'react';
import { api } from '../api.js';
import { useToast } from '../Toast.jsx';
import { Icon } from '../Icon.jsx';

export default function Logs() {
  const { show } = useToast();
  const [text, setText] = useState('');
  const [size, setSize] = useState(0);
  const [follow, setFollow] = useState(true);
  const [paused, setPaused] = useState(false);
  const sinceRef = useRef(null);
  const preRef = useRef(null);

  const load = async (incremental = false) => {
    try {
      const r = await api.logs(incremental && sinceRef.current != null ? { since: sinceRef.current } : { bytes: 65536 });
      if (incremental && sinceRef.current != null) {
        if (r.text) setText((t) => trimLines(t + r.text, 800));
      } else {
        setText(r.text || '');
      }
      sinceRef.current = r.size;
      setSize(r.size);
    } catch (e) { show('Logs: ' + e.message, 'err'); }
  };

  useEffect(() => { load(false); }, []);
  useEffect(() => {
    if (paused) return;
    const id = setInterval(() => load(true), 1500);
    return () => clearInterval(id);
  }, [paused]);
  useEffect(() => {
    if (!follow || !preRef.current) return;
    preRef.current.scrollTop = preRef.current.scrollHeight;
  }, [text, follow]);

  return (
    <>
      <div className="toolbar">
        <div style={{ display: 'flex', gap: 10, alignItems: 'center' }}>
          <span className="pill">
            <span className={'dot-badge ' + (paused ? '' : 'live')} />
            {size.toLocaleString()} bytes
          </span>
        </div>
        <div className="row" style={{ alignItems: 'center' }}>
          <label style={{ flexDirection: 'row', alignItems: 'center', gap: 6, cursor: 'pointer' }}>
            <input type="checkbox" checked={follow} onChange={(e) => setFollow(e.target.checked)} style={{ width: 'auto', accentColor: 'var(--accent)' }} />
            Follow
          </label>
          <button onClick={() => setPaused((v) => !v)}>
            {paused ? <><Icon name="play" size={14} /> Resume</> : <><Icon name="pause" size={14} /> Pause</>}
          </button>
          <button onClick={() => { sinceRef.current = null; load(false); }}>
            <Icon name="refresh" size={14} /> Reload
          </button>
          <button onClick={() => setText('')}>
            <Icon name="trash" size={14} /> Clear
          </button>
        </div>
      </div>
      <pre
        ref={preRef}
        className="log"
        style={{ maxHeight: 'calc(100vh - 200px)' }}
      >
        {text || <span className="dim">Log trống</span>}
      </pre>
    </>
  );
}

function trimLines(text, maxLines) {
  let count = 0;
  for (let i = text.length - 1; i >= 0; i--) {
    if (text.charCodeAt(i) === 10) {
      if (++count > maxLines) return text.slice(i + 1);
    }
  }
  return text;
}
