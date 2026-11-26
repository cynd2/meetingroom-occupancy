import StatusBadge from './StatusBadge';
import CardBody from './CardBody';
import ActivityChart from './ActivityChart';
import './RoomCard.css';

const calendarUrl = (calendarId) =>
  calendarId
    ? `https://calendar.google.com/calendar/r?cid=${encodeURIComponent(calendarId)}`
    : '#';

export default function RoomCard({ room }) {
  const { name, floor, seats, email, status, activity, timeLabels, calendarId, lastChecked } = room;

  return (
    <a
      className={`card card--${status}`}
      href={calendarUrl(calendarId)}
      target="_blank"
      rel="noreferrer"
    >
      <div className="card__header">
        <StatusBadge status={status} />
        <h3 className="card__name">{name}</h3>
        <p className="card__info">{floor} · {seats} seats · {email}</p>
      </div>
      <CardBody room={room} />
      <ActivityChart
        activity={activity}
        status={status}
        timeLabels={timeLabels}
        hasCamera={Boolean(lastChecked)}
      />
    </a>
  );
}
