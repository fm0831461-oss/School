using Microsoft.AspNetCore.Mvc;
using school.DTOs.Teacher;
using school.Repo.IRepo;
using Microsoft.AspNetCore.Authorization;
namespace school.Controllers
{
    [Authorize(Roles = "Teacher")]
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacher _teacherRepo;

        public TeacherController(ITeacher teacherRepo)
        {
            _teacherRepo = teacherRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _teacherRepo.GetAllTeachers();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _teacherRepo.GetTeacherById(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string name)
        {
            var result = await _teacherRepo.SearchTeacher(name);
            return Ok(result);
        }

        [HttpGet("incidents/{id}")]
        public async Task<IActionResult> GetIncidents(int id)
        {
            var result = await _teacherRepo.GetTeacherIncidents(id);
            return Ok(result);
        }
    }
}