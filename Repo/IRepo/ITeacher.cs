using school.DTOs.Teacher;
using school.Models;

namespace school.Repo.IRepo
{
    public interface ITeacher
    {
        Task<List<TeacherResponseDto>> GetAllTeachers();

        Task<TeacherResponseDto> GetTeacherById(int id);

        Task<List<TeacherResponseDto>> SearchTeacher(string name);

        Task<List<Incident>> GetTeacherIncidents(int teacherId);

        Task Save();
    }
}