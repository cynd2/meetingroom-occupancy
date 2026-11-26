import { FILTERS } from '../../constants/roomStatus';
import { useClock } from '../../hooks/useClock';
import './FilterBar.css';

export default function FilterBar({ active, onFilter }) {
  // The clock lives here so its one-second tick does not re-render the room cards.
  const clock = useClock();

  return (
    <div className="filterbar">
      <div className="filterbar__buttons">
        {FILTERS.map((f) => (
          <button
            key={f}
            className={`filterbar__btn${active === f ? ' filterbar__btn--active' : ''}`}
            onClick={() => onFilter(f)}
          >
            {f}
          </button>
        ))}
      </div>
      <span className="filterbar__clock">{clock}</span>
    </div>
  );
}
