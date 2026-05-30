using school.DTOs.Incident;
using school.Models;

namespace school.Repo.IRepo
{
    public interface IIncident
    {
        Task<Incident> GetIncidentEntityById(int id);

         void UpdateIncident(Incident incident);

  
        Task AddIncident(Incident incident);

        Task<List<IncidentResponseDto>> GetAllIncidents();

        Task<IncidentResponseDto> GetIncidentById(int id);

        Task<List<IncidentResponseDto>> GetIncidentsByStudent(int studentId);

        Task<List<IncidentResponseDto>> GetIncidentsByTeacher(int teacherId);

        Task UpdateIncidentStatus(int incidentId, string status);

        Task DeleteIncident(int id);

        Task<List<IncidentResponseDto>> GetHighSeverityIncidents();

        Task<int> GetIncidentCountForStudent(int studentId);

        Task<List<IncidentResponseDto>> GetLatestIncidents();

        Task Save();
    }
}