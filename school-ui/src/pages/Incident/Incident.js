
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";

import api from "../../services/api";
import IncidentsView from "./View";


function Incidents() {
  const { id } = useParams();

  const [incidents, setIncidents] = useState([]);
  const [loading, setLoading] = useState(true);

  const [description, setDescription] = useState("");
  const [severity, setSeverity] = useState("");
  const [editId, setEditId] = useState(null);

  useEffect(() => {
    if (id) loadIncidents();
  }, [id]);

  const loadIncidents = async () => {
    try {
      setLoading(true);
      const res = await api.get(`/Incident/student/${id}`);
      setIncidents(res.data);
    } catch (err) {
      console.log(err.response?.data || err.message);
    } finally {
      setLoading(false);
    }
  };

  const resetForm = () => {
    setDescription("");
    setSeverity("");
    setEditId(null);
  };

  const addIncident = async () => {
    try {
      await api.post("/Incident", {
        description,
        severity:
          severity === "Low"
            ? 0
            : severity === "Medium"
            ? 1
            : 2,
        status: "Open",
        date: new Date().toISOString(),
        studentId: Number(id),
        teacherId: 1
      });

      resetForm();
      loadIncidents();
    } catch (err) {
      console.log(err.response?.data || err.message);
    }
  };

  const startEdit = (incident) => {
    setEditId(incident.incidentId);
    setDescription(incident.description);

    setSeverity(
      incident.severity === 0
        ? "Low"
        : incident.severity === 1
        ? "Medium"
        : "High"
    );
  };

  const updateIncident = async () => {
    try {
      await api.put(`/Incident/${editId}`, {
        description,
        severity:
          severity === "Low"
            ? 0
            : severity === "Medium"
            ? 1
            : 2,
        status: "Open",
        date: new Date().toISOString(),
        studentId: Number(id),
        teacherId: 1
      });

      resetForm();
      loadIncidents();
    } catch (err) {
      console.log(err.response?.data || err.message);
    }
  };

  const deleteIncident = async (incidentId) => {
    try {
      await api.delete(`/Incident/${incidentId}`);
      loadIncidents();
    } catch (err) {
      console.log(err.response?.data || err.message);
    }
  };

  return (
    <IncidentsView
      loading={loading}
      incidents={incidents}
      description={description}
      severity={severity}
      editId={editId}
      setDescription={setDescription}
      setSeverity={setSeverity}
      addIncident={addIncident}
      updateIncident={updateIncident}
      deleteIncident={deleteIncident}
      startEdit={startEdit}
      resetForm={resetForm}
    />
  );
}

export default Incidents;