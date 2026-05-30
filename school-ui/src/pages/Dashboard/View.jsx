import "./Dashboard.css";
import Layout from "../../components/Layout";
import StatCard from "../../components/StatCard";

import {
  ResponsiveContainer,
  AreaChart,
  Area,
  XAxis,
  Tooltip
} from "recharts";

function DashboardView({
  student,
  incidents,
  loading,
  navigate,
  id
}) {
  const incidentCount = incidents.length;

  let behavior = "Excellent";

  if (incidentCount >= 3) {
    behavior = "Warning";
  }

  if (incidentCount >= 6) {
    behavior = "Danger";
  }

  const weeklyData = [
    { week: "W1", incidents: 1 },
    { week: "W2", incidents: 2 },
    { week: "W3", incidents: 0 },
    { week: "W4", incidents: 3 }
  ];

  if (loading) {
    return (
      <Layout>
        <h2>Loading Student Dashboard...</h2>
      </Layout>
    );
  }

  return (
    <Layout>

      <div className="student-box">
        <h2>{student.studentName}</h2>

        <p>
          <strong>Code:</strong> {student.code}
        </p>

        <p>
          <strong>Student Phone:</strong> {student.studentPhone}
        </p>

        <p>
          <strong>Parent Phone:</strong> {student.parentPhone}
        </p>
      </div>

      <div className="stats-container">

        <StatCard
          title="Incidents"
          value={incidentCount}
          color="#dc2626"
        />

        <StatCard
          title="Behavior Level"
          value={behavior}
          color="#2563eb"
        />

      </div>

      <div className="chart-box">

        <h3>Weekly Behavior</h3>

        <ResponsiveContainer width="100%" height={250}>
          <AreaChart data={weeklyData}>
            <XAxis dataKey="week" />
            <Tooltip />
            <Area
              dataKey="incidents"
              fill="#dc2626"
              stroke="#dc2626"
            />
          </AreaChart>
        </ResponsiveContainer>

      </div>

      <button
        className="incident-btn"
        onClick={() => navigate(`/incidents/${id}`)}
      >
        View Incidents
      </button>

    </Layout>
  );
}

export default DashboardView;