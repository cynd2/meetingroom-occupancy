import { ROOM_STATUS } from '../../constants/roomStatus';
import './StatusBadge.css';

export default function StatusBadge({ status }) {
  const { background, dot, text } = ROOM_STATUS[status].badge;
  return (
    <span className="status-badge" style={{ background }}>
      <span className="status-badge__dot" style={{ background: dot }} />
      <span className="status-badge__text">{text}</span>
    </span>
  );
}
