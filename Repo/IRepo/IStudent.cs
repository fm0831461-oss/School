using school.DTOs.Student;
using school.DTOs.Incident;

namespace school.Repo.IRepo
{
    public interface IStudent
    {
        // Get all students
        Task<List<StudentResponseDto>> GetAll();

        // Get student by id
        Task<StudentResponseDto> GetById(int id);

        // Get student with all incidents (full view)
        Task<StudentWithIncidentsDto> GetStudentWithIncidents(int id);

        // Get only incidents of a student
        Task<List<IncidentDto>> GetStudentIncidents(int studentId);

        // Search students by name
        Task<List<StudentResponseDto>> SearchStudent(string name);

        // Get student status (Normal / Warning / Critical)
        Task<StudentStatusDto> GetStudentStatus(int studentId);

        // Save changes
        Task Save();
    }
}