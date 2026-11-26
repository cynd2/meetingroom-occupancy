import { useState, useEffect } from 'react';
import { formatClock } from '../utils/officeTime';

// Office-time clock that ticks every second.
export function useClock() {
  const [clock, setClock] = useState(() => formatClock());

  useEffect(() => {
    const id = setInterval(() => setClock(formatClock()), 1000);
    return () => clearInterval(id);
  }, []);

  return clock;
}
