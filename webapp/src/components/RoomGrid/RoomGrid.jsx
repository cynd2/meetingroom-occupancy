import RoomCard from '../RoomCard/RoomCard';
import { ROOM_STATUS } from '../../constants/roomStatus';
import './RoomGrid.css';

// All rooms in one grid, available rooms first.
export default function RoomGrid({ rooms, filter }) {
  const visible = rooms
    .filter((room) => filter === 'All' || ROOM_STATUS[room.status].filter === filter)
    .sort((a, b) => ROOM_STATUS[a.status].order - ROOM_STATUS[b.status].order);

  if (visible.length === 0) return null;

  return (
    <section className="room-grid">
      <div className="room-grid__cards">
        {visible.map((room) => (
          <RoomCard key={room.id} room={room} />
        ))}
      </div>
    </section>
  );
}
