export async function fetchDashboard(signal) {
  const res = await fetch('/api/rooms', { signal });
  if (!res.ok) throw new Error(`Server error ${res.status}`);
  return res.json();
}
