import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";

import api from "../../services/api";
import DashboardView from "./View";

function Dashboard() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [student, setStudent] = useState(null);
  const [incidents, setIncidents] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadStudent();
  }, []);

  const loadStudent = async () => {
    try {
      setLoading(true);

      const stu = await api.get(`/Student/${id}`);
      const inc = await api.get(`/Incident/student/${id}`);

      setStudent(stu.data);
      setIncidents(inc.data);
    } catch (err) {
      console.log(err.response?.data || err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardView
      student={student}
      incidents={incidents}
      loading={loading}
      navigate={navigate}
      id={id}
    />
  );
}

export default Dashboard;