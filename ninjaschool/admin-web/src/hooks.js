import { useEffect, useRef, useState, useCallback } from 'react';

/**
 * usePolling — call `fetcher` immediately and on a fixed interval while the
 * `enabled` flag is true. Returns {data, error, loading, refresh}.
 */
export function usePolling(fetcher, intervalMs, enabled = true, deps = []) {
  const [data, setData] = useState(null);
  const [error, setError] = useState(null);
  const [loading, setLoading] = useState(true);
  const fetcherRef = useRef(fetcher);
  fetcherRef.current = fetcher;

  const run = useCallback(async () => {
    try {
      const v = await fetcherRef.current();
      setData(v);
      setError(null);
    } catch (e) {
      setError(e);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    if (!enabled) return;
    run();
    if (!intervalMs) return;
    const id = setInterval(run, intervalMs);
    return () => clearInterval(id);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [enabled, intervalMs, ...deps]);

  return { data, error, loading, refresh: run };
}

/** Form state hook with reset + setField. */
export function useForm(initial) {
  const [state, setState] = useState(initial);
  const setField = (key) => (eOrValue) => {
    const v = eOrValue && eOrValue.target ? eOrValue.target.value : eOrValue;
    setState((s) => ({ ...s, [key]: v }));
  };
  const reset = () => setState(initial);
  return { state, setField, reset, setState };
}

/** Debounce a value (for search inputs etc.) */
export function useDebounced(value, ms = 250) {
  const [v, setV] = useState(value);
  useEffect(() => {
    const id = setTimeout(() => setV(value), ms);
    return () => clearTimeout(id);
  }, [value, ms]);
  return v;
}

/**
 * useHashRoute — keep React state in sync with `window.location.hash`.
 * Returns [current, setCurrent]. Reload preserves the route, back/forward navigates.
 */
export function useHashRoute(defaultRoute = '') {
  const [route, setRoute] = useState(() => readHash() || defaultRoute);

  useEffect(() => {
    const onChange = () => setRoute(readHash() || defaultRoute);
    window.addEventListener('hashchange', onChange);
    return () => window.removeEventListener('hashchange', onChange);
  }, [defaultRoute]);

  const navigate = useCallback((next) => {
    if (next === route) return;
    // Use replaceState for the very first navigation so back-button doesn't loop on initial mount
    window.location.hash = next;
  }, [route]);

  return [route, navigate];
}

function readHash() {
  return (window.location.hash || '').replace(/^#/, '');
}
