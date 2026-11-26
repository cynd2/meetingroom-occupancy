function MetaRow({ label, children }) {
  return (
    <div className="card__meta-row">
      <span>{label}</span>
      <span>{children}</span>
    </div>
  );
}

function FreeDetails({ room: { nextBooking, lastChecked } }) {
  return (
    <>
      <MetaRow label="next booking">{nextBooking?.range ?? '—'}</MetaRow>
      {nextBooking && (
        <MetaRow label="begin at">{nextBooking.beginAt} ({nextBooking.minsLeft} min left)</MetaRow>
      )}
      {lastChecked && <MetaRow label="last checked">{lastChecked}</MetaRow>}
    </>
  );
}

function OccupiedDetails({ room: { currentBooking } }) {
  return (
    <>
      <MetaRow label="begin at">{currentBooking?.startsAt}</MetaRow>
      <MetaRow label="ends at">{currentBooking?.endsAt} ({currentBooking?.minsLeft} min left)</MetaRow>
    </>
  );
}

function GhostDetails({ room: { currentBooking, emptyForMins } }) {
  return (
    <>
      <MetaRow label="ends at">{currentBooking?.endsAt} ({currentBooking?.minsLeft} min left)</MetaRow>
      <MetaRow label="empty for">{emptyForMins} minutes</MetaRow>
    </>
  );
}

function SquatterDetails({ room: { occupiedForMins } }) {
  return (
    <>
      <MetaRow label="booking">—</MetaRow>
      <MetaRow label="occupied for">{occupiedForMins} minutes</MetaRow>
    </>
  );
}

const DETAILS_BY_STATUS = {
  free: FreeDetails,
  occupied: OccupiedDetails,
  ghost: GhostDetails,
  squatter: SquatterDetails,
};

export default function CardBody({ room }) {
  const Details = DETAILS_BY_STATUS[room.status];

  return (
    <div className="card__body">
      <Details room={room} />
    </div>
  );
}
