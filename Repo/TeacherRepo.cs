using Microsoft.EntityFrameworkCore;
using school.Data;
using school.DTOs.Teacher;
using school.Models;
using school.Repo.IRepo;

namespace school.Repo
{
    public class TeacherRepo : ITeacher
    {
        private readonly AppDbContext db;

        public TeacherRepo(AppDbContext db)
        {
            this.db = db;
        }

        public async Task<List<TeacherResponseDto>> GetAllTeachers()
        {
            return await db.Teachers
                .Select(t => new TeacherResponseDto
                {
                    TeacherId = t.TeacherId,
                    TeacherName = t.TeacherName,
                    Subject = t.Subject,
                    Phone = t.Phone
                })
                .ToListAsync();
        }

        public async Task<TeacherResponseDto> GetTeacherById(int id)
        {
            return await db.Teachers
                .Where(t => t.TeacherId == id)
                .Select(t => new TeacherResponseDto
                {
                    TeacherId = t.TeacherId,
                    TeacherName = t.TeacherName,
                    Subject = t.Subject,
                    Phone = t.Phone
                })
                .FirstOrDefaultAsync();
        }

        public Task<List<Incident>> GetTeacherIncidents(int teacherId)
        {
            return db.Incidents
                .Where(i => i.TeacherId == teacherId)
                .Include(i => i.Student)
                .ToListAsync();
        }

        public async Task<List<TeacherResponseDto>> SearchTeacher(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return await db.Teachers
                    .Select(t => new TeacherResponseDto
                    {
                        TeacherId = t.TeacherId,
                        TeacherName = t.TeacherName,
                        Subject = t.Subject,
                        Phone = t.Phone
                    })
                    .ToListAsync();
            }

            return await db.Teachers
                .Where(t => t.TeacherName.Contains(name))
                .Select(t => new TeacherResponseDto
                {
                    TeacherId = t.TeacherId,
                    TeacherName = t.TeacherName,
                    Subject = t.Subject,
                    Phone = t.Phone
                })
                .ToListAsync();
        }

        public async Task Save()
        {
            await db.SaveChangesAsync();
        }
    }
}