function StatCard({ title, value, color }) {
  return (
    <div style={{
      background: "white",
      padding: 20,
      borderRadius: 12,
      boxShadow: "0 2px 10px rgba(0,0,0,0.05)",
      flex: 1
    }}>
      <h4 style={{ margin: 0, color: "#666" }}>{title}</h4>
      <h2 style={{ color }}>{value}</h2>
    </div>
  );
}

export default StatCard;