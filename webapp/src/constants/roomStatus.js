const GREEN = '#5D8623';
const RED = '#B02626';

// Everything the UI needs to know about each status returned by the API.
// Card background colors live in RoomCard.css (.card--<status>).
export const ROOM_STATUS = {
  free: {
    order: 0,
    filter: 'Free',
    badge: { text: 'FREE', background: '#C0DD97', dot: GREEN },
    chartColor: GREEN,
  },
  ghost: {
    order: 1,
    filter: 'Free',
    badge: { text: 'FREE', background: '#FAC775', dot: '#DF8E0B' },
    chartColor: GREEN,
  },
  occupied: {
    order: 2,
    filter: 'Occupied',
    badge: { text: 'OCCUPIED', background: '#F09595', dot: RED },
    chartColor: RED,
  },
  squatter: {
    order: 3,
    filter: 'Occupied',
    badge: { text: 'OCCUPIED', background: '#BEBEBE', dot: '#6B6761' },
    chartColor: RED,
  },
};

export const FILTERS = ['All', 'Free', 'Occupied'];
