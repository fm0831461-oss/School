// using Microsoft.EntityFrameworkCore;
// using school.Data;
// using school.DTOs.Incident;
// using school.Models;
// using school.Repo.IRepo;

// namespace school.Repo
// {
//     public class IncidentRepo : IIncident
//     {
//         private readonly AppDbContext db;

//         public IncidentRepo(AppDbContext db)
//         {
//             this.db = db;
//         }


// public async Task UpdateIncident(Incident incident)
// {
//     db.Incidents.Update(incident);
// }
//         public async Task AddIncident(Incident incident)
//         {
//             await db.Incidents.AddAsync(incident);
//         }

//         public async Task DeleteIncident(int id)
//         {
//             var incident = await db.Incidents
//                 .FirstOrDefaultAsync(i => i.IncidentId == id);

//             if (incident != null)
//                 db.Incidents.Remove(incident);
//         }

//         public async Task<List<IncidentResponseDto>> GetAllIncidents()
//         {
//             return await db.Incidents
//                 .Include(i => i.Student)
//                 .Include(i => i.Teacher)
//                 .Select(i => new IncidentResponseDto
//                 {
//                     IncidentId = i.IncidentId,
//                     Description = i.Description,
//                     Status = i.Status,
//                     Date = i.Date,
//                     Severity = i.Severity.ToString(),

//                     StudentId = i.StudentId,
//                     StudentName = i.Student.StudentName,

//                     TeacherId = i.TeacherId,
//                     TeacherName = i.Teacher.TeacherName
//                 })
//                 .ToListAsync();
//         }

//         public async Task<IncidentResponseDto> GetIncidentById(int id)
//         {
//             return await db.Incidents
//                 .Include(i => i.Student)
//                 .Include(i => i.Teacher)
//                 .Where(i => i.IncidentId == id)
//                 .Select(i => new IncidentResponseDto
//                 {
//                     IncidentId = i.IncidentId,
//                     Description = i.Description,
//                     Status = i.Status,
//                     Date = i.Date,
//                     Severity = i.Severity.ToString(),

//                     StudentId = i.StudentId,
//                     StudentName = i.Student.StudentName,

//                     TeacherId = i.TeacherId,
//                     TeacherName = i.Teacher.TeacherName
//                 })
//                 .FirstOrDefaultAsync();
//         }

//         public async Task<List<IncidentResponseDto>> GetIncidentsByStudent(int studentId)
//         {
//             return await db.Incidents
//                 .Where(i => i.StudentId == studentId)
//                 .Include(i => i.Teacher)
//                 .Select(i => new IncidentResponseDto
//                 {
//                     IncidentId = i.IncidentId,
//                     Description = i.Description,
//                     Status = i.Status,
//                     Date = i.Date,
//                     Severity = i.Severity.ToString(),

//                     StudentId = i.StudentId,
//                     TeacherId = i.TeacherId,
//                     TeacherName = i.Teacher.TeacherName
//                 })
//                 .ToListAsync();
//         }



//         public async Task<List<IncidentResponseDto>> GetIncidentsByTeacher(int teacherId)
//         {
//             return await db.Incidents
//                 .Where(i => i.TeacherId == teacherId)
//                 .Include(i => i.Student)
//                 .Select(i => new IncidentResponseDto
//                 {
//                     IncidentId = i.IncidentId,
//                     Description = i.Description,
//                     Status = i.Status,
//                     Date = i.Date,
//                     Severity = i.Severity.ToString(),

//                     StudentId = i.StudentId,
//                     StudentName = i.Student.StudentName,

//                     TeacherId = i.TeacherId
//                 })
//                 .ToListAsync();
//         }

//         public async Task<List<IncidentResponseDto>> GetHighSeverityIncidents()
//         {
//             return await db.Incidents
//                 .Where(i => i.Severity == Severity.High)
//                 .Include(i => i.Student)
//                 .Include(i => i.Teacher)
//                 .Select(i => new IncidentResponseDto
//                 {
//                     IncidentId = i.IncidentId,
//                     Description = i.Description,
//                     Status = i.Status,
//                     Date = i.Date,
//                     Severity = i.Severity.ToString(),

//                     StudentId = i.StudentId,
//                     StudentName = i.Student.StudentName,

//                     TeacherId = i.TeacherId,
//                     TeacherName = i.Teacher.TeacherName
//                 })
//                 .ToListAsync();
//         }

//         public async Task<List<IncidentResponseDto>> GetLatestIncidents()
//         {
//             return await db.Incidents
//                 .OrderByDescending(i => i.IncidentId)
//                 .Take(10)
//                 .Include(i => i.Student)
//                 .Include(i => i.Teacher)
//                 .Select(i => new IncidentResponseDto
//                 {
//                     IncidentId = i.IncidentId,
//                     Description = i.Description,
//                     Status = i.Status,
//                     Date = i.Date,
//                     Severity = i.Severity.ToString(),

//                     StudentId = i.StudentId,
//                     StudentName = i.Student.StudentName,

//                     TeacherId = i.TeacherId,
//                     TeacherName = i.Teacher.TeacherName
//                 })
//                 .ToListAsync();
//         }

//         public async Task UpdateIncidentStatus(int incidentId, string status)
//         {
//             var incident = await db.Incidents
//                 .FirstOrDefaultAsync(i => i.IncidentId == incidentId);

//             if (incident != null)
//                 incident.Status = status;
//         }

//         public async Task<int> GetIncidentCountForStudent(int studentId)
//         {
//             return await db.Incidents
//                 .CountAsync(i => i.StudentId == studentId);
//         }

//         public async Task Save()
//         {
//             await db.SaveChangesAsync();
//         }
//     }
// }



using Microsoft.EntityFrameworkCore;
using school.Data;
using school.DTOs.Incident;
using school.Models;
using school.Repo.IRepo;

namespace school.Repo
{
    public class IncidentRepo : IIncident
    {
        private readonly AppDbContext db;

        public IncidentRepo(AppDbContext db)
        {
            this.db = db;
        }

        // ================= CREATE =================
        public async Task AddIncident(Incident incident)
        {
            await db.Incidents.AddAsync(incident);
        }

        // ================= UPDATE ENTITY =================
        public void UpdateIncident(Incident incident)
        {
            db.Incidents.Update(incident);
        }

        // ================= DELETE =================
        public async Task DeleteIncident(int id)
        {
            var incident = await db.Incidents
                .FirstOrDefaultAsync(i => i.IncidentId == id);

            if (incident != null)
                db.Incidents.Remove(incident);
        }

        // ================= GET ENTITY (IMPORTANT FOR UPDATE) =================
        public async Task<Incident> GetIncidentEntityById(int id)
        {
            return await db.Incidents
                .FirstOrDefaultAsync(i => i.IncidentId == id);
        }

        // ================= GET ALL =================
        public async Task<List<IncidentResponseDto>> GetAllIncidents()
        {
            return await db.Incidents
                .Include(i => i.Student)
                .Include(i => i.Teacher)
                .Select(i => new IncidentResponseDto
                {
                    IncidentId = i.IncidentId,
                    Description = i.Description,
                    Status = i.Status,
                    Date = i.Date,
                    Severity = i.Severity.ToString(),

                    StudentId = i.StudentId,
                    StudentName = i.Student.StudentName,

                    TeacherId = i.TeacherId,
                    TeacherName = i.Teacher.TeacherName
                })
                .ToListAsync();
        }

        // ================= GET BY ID (DTO) =================
        public async Task<IncidentResponseDto> GetIncidentById(int id)
        {
            return await db.Incidents
                .Include(i => i.Student)
                .Include(i => i.Teacher)
                .Where(i => i.IncidentId == id)
                .Select(i => new IncidentResponseDto
                {
                    IncidentId = i.IncidentId,
                    Description = i.Description,
                    Status = i.Status,
                    Date = i.Date,
                    Severity = i.Severity.ToString(),

                    StudentId = i.StudentId,
                    StudentName = i.Student.StudentName,

                    TeacherId = i.TeacherId,
                    TeacherName = i.Teacher.TeacherName
                })
                .FirstOrDefaultAsync();
        }

        // ================= BY STUDENT =================
        public async Task<List<IncidentResponseDto>> GetIncidentsByStudent(int studentId)
        {
            return await db.Incidents
                .Where(i => i.StudentId == studentId)
                .Include(i => i.Teacher)
                .Select(i => new IncidentResponseDto
                {
                    IncidentId = i.IncidentId,
                    Description = i.Description,
                    Status = i.Status,
                    Date = i.Date,
                    Severity = i.Severity.ToString(),

                    StudentId = i.StudentId,
                    TeacherId = i.TeacherId,
                    TeacherName = i.Teacher.TeacherName
                })
                .ToListAsync();
        }

        // ================= BY TEACHER =================
        public async Task<List<IncidentResponseDto>> GetIncidentsByTeacher(int teacherId)
        {
            return await db.Incidents
                .Where(i => i.TeacherId == teacherId)
                .Include(i => i.Student)
                .Select(i => new IncidentResponseDto
                {
                    IncidentId = i.IncidentId,
                    Description = i.Description,
                    Status = i.Status,
                    Date = i.Date,
                    Severity = i.Severity.ToString(),

                    StudentId = i.StudentId,
                    StudentName = i.Student.StudentName,

                    TeacherId = i.TeacherId,
                    TeacherName = i.Teacher.TeacherName
                })
                .ToListAsync();
        }

        // ================= HIGH SEVERITY =================
        public async Task<List<IncidentResponseDto>> GetHighSeverityIncidents()
        {
            return await db.Incidents
                .Where(i => i.Severity == Severity.High)
                .Include(i => i.Student)
                .Include(i => i.Teacher)
                .Select(i => new IncidentResponseDto
                {
                    IncidentId = i.IncidentId,
                    Description = i.Description,
                    Status = i.Status,
                    Date = i.Date,
                    Severity = i.Severity.ToString(),

                    StudentId = i.StudentId,
                    StudentName = i.Student.StudentName,

                    TeacherId = i.TeacherId,
                    TeacherName = i.Teacher.TeacherName
                })
                .ToListAsync();
        }

        // ================= LATEST =================
        public async Task<List<IncidentResponseDto>> GetLatestIncidents()
        {
            return await db.Incidents
                .OrderByDescending(i => i.IncidentId)
                .Take(10)
                .Include(i => i.Student)
                .Include(i => i.Teacher)
                .Select(i => new IncidentResponseDto
                {
                    IncidentId = i.IncidentId,
                    Description = i.Description,
                    Status = i.Status,
                    Date = i.Date,
                    Severity = i.Severity.ToString(),

                    StudentId = i.StudentId,
                    StudentName = i.Student.StudentName,

                    TeacherId = i.TeacherId,
                    TeacherName = i.Teacher.TeacherName
                })
                .ToListAsync();
        }

        // ================= STATUS UPDATE =================
        public async Task UpdateIncidentStatus(int incidentId, string status)
        {
            var incident = await db.Incidents
                .FirstOrDefaultAsync(i => i.IncidentId == incidentId);

            if (incident != null)
                incident.Status = status;
        }

        // ================= COUNT =================
        public async Task<int> GetIncidentCountForStudent(int studentId)
        {
            return await db.Incidents
                .CountAsync(i => i.StudentId == studentId);
        }

        // ================= SAVE =================
        public async Task Save()
        {
            await db.SaveChangesAsync();
        }
    }
}