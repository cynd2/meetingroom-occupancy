import { AreaChart, Area, XAxis, YAxis, ResponsiveContainer } from 'recharts';
import { ROOM_STATUS } from '../../constants/roomStatus';
import { formatChartLabel } from '../../utils/officeTime';
import './ActivityChart.css';

const WINDOW_MINUTES = 15;
const NO_CAMERA_COLOR = '#ccc';

// A flat line for rooms without readings, one point per minute.
function makeZeroData() {
  const now = Date.now();
  return Array.from({ length: WINDOW_MINUTES }, (_, i) => ({
    t: formatChartLabel(new Date(now - (WINDOW_MINUTES - 1 - i) * 60_000)),
    v: 0,
  }));
}

export default function ActivityChart({ activity, status, timeLabels, hasCamera }) {
  const hasActivity = Boolean(activity?.length);
  const data = hasActivity ? activity : makeZeroData();
  const noCamera = !hasActivity && !hasCamera;
  const color = noCamera ? NO_CAMERA_COLOR : ROOM_STATUS[status].chartColor;

  return (
    <div className="activity-chart">
      <span className="activity-chart__label">last {WINDOW_MINUTES} min activity</span>
      <div className="activity-chart__area">
        <ResponsiveContainer width="100%" height={36}>
          <AreaChart data={data} margin={{ top: 4, right: 0, left: 0, bottom: 0 }}>
            <XAxis dataKey="t" hide />
            <YAxis hide domain={[0, 1]} />
            <Area
              type="linear"
              dataKey="v"
              stroke={color}
              strokeWidth={2.5}
              fill={color}
              fillOpacity={0.25}
              dot={{ r: 3, fill: noCamera ? NO_CAMERA_COLOR : '#000', strokeWidth: 0 }}
              isAnimationActive={false}
            />
          </AreaChart>
        </ResponsiveContainer>
        {noCamera && (
          <span className="activity-chart__no-camera">camera not connected</span>
        )}
      </div>
      {timeLabels?.length > 0 && (
        <div className="activity-chart__times">
          {timeLabels.map((t, i) => (
            <span key={i}>{t}</span>
          ))}
        </div>
      )}
    </div>
  );
}
