using AutoMapper;
using Microsoft.EntityFrameworkCore;
using school.Data;
using school.DTOs.Student;
using school.DTOs.Incident;
using school.Repo.IRepo;
using school.Models;
namespace school.Repo
{
    public class StudentRepo : IStudent
    {
        private readonly AppDbContext db;
        private readonly IMapper _mapper;

        public StudentRepo(AppDbContext db, IMapper mapper)
        {
            this.db = db;
            _mapper = mapper;
        }

        public async Task<List<StudentResponseDto>> GetAll()
        {
            var students = await db.Students.ToListAsync();
            return _mapper.Map<List<StudentResponseDto>>(students);
        }

        public async Task<StudentResponseDto> GetById(int id)
        {
            var student = await db.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            return student == null
                ? null
                : _mapper.Map<StudentResponseDto>(student);
        }

        public async Task<StudentWithIncidentsDto> GetStudentWithIncidents(int id)
        {
            var student = await db.Students
                .Include(s => s.Incidents)
                .FirstOrDefaultAsync(s => s.StudentId == id);

            return student == null
                ? null
                : _mapper.Map<StudentWithIncidentsDto>(student);
        }

       public async Task<List<IncidentDto>> GetStudentIncidents(int studentId)
{
    var incidents = await db.Incidents
        .Where(i => i.StudentId == studentId)
        .ToListAsync();

    return _mapper.Map<List<IncidentDto>>(incidents);
}
      public async Task<StudentStatusDto> GetStudentStatus(int studentId)
{
    var count = await db.Incidents
        .CountAsync(i => i.StudentId == studentId);

    string status;

    if (count <= 1)
        status = "Normal";
    else if (count <= 3)
        status = "Warning";
    else
        status = "Critical";

    return new StudentStatusDto
    {
        StudentId = studentId,
        Status = status
    };
}
        public async Task<List<StudentResponseDto>> SearchStudent(string name)
        {
            var query = db.Students.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(s => s.StudentName.Contains(name));

            var students = await query.ToListAsync();

            return _mapper.Map<List<StudentResponseDto>>(students);
        }

        public async Task Save()
        {
            await db.SaveChangesAsync();
        }
    }
}