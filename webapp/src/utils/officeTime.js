// The dashboard always shows Jakarta time (WIB, UTC+7), whatever the viewer's time zone.
const OFFSET_MS = 7 * 60 * 60 * 1000;

const pad = (n) => String(n).padStart(2, '0');

// Reading the UTC fields of the shifted date gives the office wall-clock time.
function toOfficeParts(date) {
  const shifted = new Date(date.getTime() + OFFSET_MS);
  return {
    hh: pad(shifted.getUTCHours()),
    mm: pad(shifted.getUTCMinutes()),
    ss: pad(shifted.getUTCSeconds()),
  };
}

export function formatClock(date = new Date()) {
  const { hh, mm, ss } = toOfficeParts(date);
  return `${hh}:${mm}:${ss} WIB`;
}

// Same "HH.mm" format the API uses for activity points.
export function formatChartLabel(date) {
  const { hh, mm } = toOfficeParts(date);
  return `${hh}.${mm}`;
}
