
using Microsoft.AspNetCore.Mvc;
using school.DTOs.Student;
using school.Repo.IRepo;
using Microsoft.AspNetCore.Authorization;
namespace school.Controllers
{
   [Authorize(Roles = "Teacher")]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudent _studentRepo;

        public StudentController(IStudent studentRepo)
        {
            _studentRepo = studentRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _studentRepo.GetAll();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _studentRepo.GetById(id);

            if (result == null)
                return NotFound("Student not found");

            return Ok(result);
        }

        [HttpGet("with-incidents/{id}")]
        public async Task<IActionResult> GetWithIncidents(int id)
        {
            var result = await _studentRepo.GetStudentWithIncidents(id);

            if (result == null)
                return NotFound("Student not found");

            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            var result = await _studentRepo.SearchStudent(name);
            return Ok(result);
        }

        [HttpGet("status/{id}")]
        public async Task<IActionResult> GetStatus(int id)
        {
            var result = await _studentRepo.GetStudentStatus(id);
            return Ok(result);
        }
        
    }
    
}