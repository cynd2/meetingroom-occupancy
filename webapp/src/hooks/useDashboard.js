import { useState, useEffect } from 'react';
import { fetchDashboard } from '../api/rooms';

const POLL_INTERVAL_MS = 60_000;
const EMPTY_SUMMARY = { total: 0, free: 0, occupied: 0 };

// Loads the dashboard on mount, then refreshes it every minute.
export function useDashboard() {
  const [state, setState] = useState({
    rooms: [],
    summary: EMPTY_SUMMARY,
    loading: true,
    error: null,
  });

  useEffect(() => {
    const controller = new AbortController();

    async function load() {
      try {
        const data = await fetchDashboard(controller.signal);
        setState({
          rooms: (data.floors ?? []).flatMap((floor) => floor.rooms),
          summary: data.summary ?? EMPTY_SUMMARY,
          loading: false,
          error: null,
        });
      } catch (err) {
        if (controller.signal.aborted) return;
        // Keep the last summary on screen while the server is unreachable.
        setState((previous) => ({ ...previous, loading: false, error: err.message }));
      }
    }

    load();
    const id = setInterval(load, POLL_INTERVAL_MS);

    return () => {
      controller.abort();
      clearInterval(id);
    };
  }, []);

  return state;
}
