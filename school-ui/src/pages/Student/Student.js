import { useEffect, useState } from "react";
import api from "../../services/api";
import Navbar from "../../components/Navbar";
import { useNavigate } from "react-router-dom";
import "./Student.css";
function Students() {
  const [students, setStudents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");

  const navigate = useNavigate();

  useEffect(() => {
    loadStudents();
  }, []);

  const loadStudents = async () => {
    try {
      setLoading(true);

      const res = await api.get("/Student");
      setStudents(res.data);

    } catch (err) {
      console.log("Error loading students:", err.response?.data || err.message);
    } finally {
      setLoading(false);
    }
  };

  const filteredStudents = students.filter((s) =>
    s.studentName.toLowerCase().includes(search.toLowerCase())
  );

  if (loading) {
    return (
      <div>
        <Navbar />
        <h3 className="loading">Loading Students...</h3>
      </div>
    );
  }

  return (
    <div className="students-container">

      <Navbar />

      <h1 className="page-title">Students</h1>

      <input
        className="search-input"
        placeholder="Search student..."
        value={search}
        onChange={(e) => setSearch(e.target.value)}
      />

      <table className="students-table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Code</th>
            <th>Student Phone</th>
            <th>Parent Phone</th>
            <th>Actions</th>
          </tr>
        </thead>

        <tbody>
          {filteredStudents.map((s) => (
            <tr key={s.studentId}>
              <td>{s.studentName}</td>
              <td>{s.code}</td>
              <td>{s.studentPhone}</td>
              <td>{s.parentPhone}</td>

              <td>
                <button
                  className="btn-dashboard"
                  onClick={() => navigate(`/dashboard/${s.studentId}`)}
                >
                  Dashboard
                </button>

                <button
                  className="btn-incidents"
                  onClick={() => navigate(`/incidents/${s.studentId}`)}
                >
                  Incidents
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

    </div>
  );
}

export default Students;