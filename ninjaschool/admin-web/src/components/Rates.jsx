import { useEffect, useState } from 'react';
import { api } from '../api.js';
import { useToast } from '../Toast.jsx';
import { Icon } from '../Icon.jsx';

const FIELDS = [
  { key: 'maxPercentAdd',  icon: 'flame',     label: 'Tỷ lệ đập đồ',      unit: '%',     min: 0, max: 100, step: 1, scale: 100 },
  { key: 'dropRate',       icon: 'gift',      label: 'Tỷ lệ rớt đồ',      unit: 'x',     min: 0, max: 10, step: 0.1, scale: 1 },
  { key: 'expRate',        icon: 'zap',       label: 'Tỷ lệ EXP',         unit: 'x',     min: 1, max: 50, step: 1, scale: 1 },
  { key: 'sale',           icon: 'ticket',    label: 'Chiết khấu shop',   unit: '%',     min: 0, max: 90, step: 5, scale: 1 },
  { key: 'shinwaFee',      icon: 'database',  label: 'Phí Shinwa',        unit: 'xu',    min: 0, max: 100000, step: 1000, scale: 1 },
  { key: 'ipAddressLimit', icon: 'shield',    label: 'Giới hạn / IP',     unit: '',      min: 1, max: 100, step: 1, scale: 1 },
];

export default function Rates() {
  const { show } = useToast();
  const [values, setValues] = useState(null);
  const [savingKey, setSavingKey] = useState(null);

  useEffect(() => {
    api.info().then((d) => {
      setValues({
        maxPercentAdd: Math.round((d.maxPercentAdd ?? 0) * 100),
        dropRate: d.dropRate ?? 1,
        expRate: d.expRate ?? 1,
        sale: d.sale ?? 0,
        shinwaFee: d.shinwaFee ?? 0,
        ipAddressLimit: d.ipAddressLimit ?? 20,
      });
    }).catch((e) => show('Load: ' + e.message, 'err'));
  }, []);

  if (!values) return <div className="card mut">Đang tải…</div>;

  const onChange = (k) => (e) => setValues((s) => ({ ...s, [k]: +e.target.value }));

  const onCommit = (f) => async () => {
    setSavingKey(f.key);
    try {
      const v = f.scale === 100 ? values[f.key] / 100 : values[f.key];
      await api.saveConfig({ [f.key]: v });
      show(`${f.label}: ${values[f.key]}${f.unit}`, 'ok');
    } catch (e) {
      show('Save: ' + e.message, 'err');
    } finally {
      setSavingKey(null);
    }
  };

  return (
    <div className="grid">
      {FIELDS.map((f) => (
        <div className="card" key={f.key}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 10, marginBottom: 14 }}>
            <div className="stat-icon" style={{ width: 32, height: 32 }}>
              <Icon name={f.icon} size={16} />
            </div>
            <div style={{ flex: 1 }}>
              <div style={{ fontSize: 13, color: 'var(--fg-mut)' }}>{f.label}</div>
              <div style={{ fontSize: 20, fontWeight: 600 }} className="tabular">
                {values[f.key]}<span style={{ fontSize: 13, color: 'var(--fg-mut)', marginLeft: 4 }}>{f.unit}</span>
              </div>
            </div>
          </div>
          <input
            type="range"
            min={f.min}
            max={f.max}
            step={f.step}
            value={values[f.key]}
            onChange={onChange(f.key)}
            onMouseUp={onCommit(f)}
            onTouchEnd={onCommit(f)}
            style={{ width: '100%', accentColor: 'var(--accent)' }}
          />
          <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: 11, color: 'var(--fg-dim)' }}>
            <span>{f.min}{f.unit}</span>
            <span>{savingKey === f.key ? 'đang lưu…' : ' '}</span>
            <span>{f.max}{f.unit}</span>
          </div>
        </div>
      ))}
    </div>
  );
}
