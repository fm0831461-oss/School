import Layout from "../../components/Layout";
import "./Incident.css";

function IncidentsView({
  loading,
  incidents,
  description,
  severity,
  editId,
  setDescription,
  setSeverity,
  addIncident,
  updateIncident,
  deleteIncident,
  startEdit,
  resetForm
}) {
  if (loading) {
    return (
      <Layout>
        <h3>Loading...</h3>
      </Layout>
    );
  }

  return (
    <Layout>
      <h2>Student Incidents</h2>

      {/* FORM */}
      <div className="form">
        <input
          placeholder="Description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
        />

        <select value={severity} onChange={(e) => setSeverity(e.target.value)}>
          <option value="" disabled>
            Severity
          </option>
          <option value="Low">Low</option>
          <option value="Medium">Medium</option>
          <option value="High">High</option>
        </select>

        {editId ? (
          <>
            <button onClick={updateIncident}>Update Incident</button>
            <button onClick={resetForm}>Cancel</button>
          </>
        ) : (
          <button onClick={addIncident}>Add Incident</button>
        )}
      </div>

      {/* TABLE */}
      <table className="table">
        <thead>
          <tr>
            <th>Description</th>
            <th>Severity</th>
            <th>Status</th>
            <th>Date</th>
            <th>Action</th>
          </tr>
        </thead>

        <tbody>
          {incidents.map((i) => (
            <tr key={i.incidentId}>
              <td>{i.description}</td>
              <td>{i.severity}</td>
              <td>{i.status}</td>
              <td>{new Date(i.date).toLocaleString()}</td>

              <td>
                <button onClick={() => startEdit(i)}>Edit</button>
                <button onClick={() => deleteIncident(i.incidentId)}>
                  Delete
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </Layout>
  );
}

export default IncidentsView;