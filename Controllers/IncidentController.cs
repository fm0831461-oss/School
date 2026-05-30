using Microsoft.AspNetCore.Mvc;
using school.Models;
using school.Repo.IRepo;
using Microsoft.AspNetCore.Authorization;
using school.DTOs.Incident;
namespace school.Controllers
{
    [Authorize(Roles = "Teacher")]
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentController : ControllerBase
    {
        private readonly IIncident _incidentRepo;

        public IncidentController(IIncident incidentRepo)
        {
            _incidentRepo = incidentRepo;
        }






[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, IncidentUpdateDto dto)
{
    var existing = await _incidentRepo.GetIncidentEntityById(id);

    if (existing == null)
        return NotFound();

    if (dto.Description != null)
        existing.Description = dto.Description;

    if (dto.Severity != null)
        existing.Severity = dto.Severity.Value;

    if (dto.Status != null)
        existing.Status = dto.Status;

    if (dto.Date != null)
        existing.Date = dto.Date.Value;

    if (dto.StudentId != null)
        existing.StudentId = dto.StudentId.Value;

    if (dto.TeacherId != null)
        existing.TeacherId = dto.TeacherId.Value;

    await _incidentRepo.Save();

    return Ok("Updated Successfully");
}



        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _incidentRepo.GetAllIncidents();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _incidentRepo.GetIncidentById(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Incident incident)
        {
            await _incidentRepo.AddIncident(incident);
            await _incidentRepo.Save();

            return Ok("Incident Created");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _incidentRepo.DeleteIncident(id);
            await _incidentRepo.Save();

            return Ok("Deleted");
        }

        [HttpPut("status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            await _incidentRepo.UpdateIncidentStatus(id, status);
            await _incidentRepo.Save();

            return Ok("Status Updated");
        }

        [HttpGet("student/{id}")]
        public async Task<IActionResult> GetByStudent(int id)
        {
            var result = await _incidentRepo.GetIncidentsByStudent(id);
            return Ok(result);
        }

        [HttpGet("teacher/{id}")]
        public async Task<IActionResult> GetByTeacher(int id)
        {
            var result = await _incidentRepo.GetIncidentsByTeacher(id);
            return Ok(result);
        }

        [HttpGet("latest")]
        public async Task<IActionResult> Latest()
        {
            var result = await _incidentRepo.GetLatestIncidents();
            return Ok(result);
        }

        [HttpGet("high")]
        public async Task<IActionResult> HighSeverity()
        {
            var result = await _incidentRepo.GetHighSeverityIncidents();
            return Ok(result);
        }

        [HttpGet("count/{studentId}")]
        public async Task<IActionResult> Count(int studentId)
        {
            var result = await _incidentRepo.GetIncidentCountForStudent(studentId);
            return Ok(result);
        }
    }
}