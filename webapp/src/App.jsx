import { useState } from 'react';
import TopBar from './components/TopBar/TopBar';
import FilterBar from './components/FilterBar/FilterBar';
import RoomGrid from './components/RoomGrid/RoomGrid';
import StatusMessage from './components/StatusMessage/StatusMessage';
import { useDashboard } from './hooks/useDashboard';
import './App.css';

function Content({ rooms, filter, loading, error }) {
  if (loading) return <StatusMessage>Loading rooms…</StatusMessage>;
  if (error) return <StatusMessage isError>Could not reach the server: {error}</StatusMessage>;
  return <RoomGrid rooms={rooms} filter={filter} />;
}

export default function App() {
  const [filter, setFilter] = useState('All');
  const { rooms, summary, loading, error } = useDashboard();

  return (
    <>
      <TopBar summary={summary} />
      <FilterBar active={filter} onFilter={setFilter} />
      <Content rooms={rooms} filter={filter} loading={loading} error={error} />
    </>
  );
}
