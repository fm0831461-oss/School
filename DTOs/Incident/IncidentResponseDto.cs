using school.Models;
namespace school.DTOs.Incident
{
    public class IncidentResponseDto
    {
        public int IncidentId { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
        // public Severity Severity { get; set; } 
public string Severity { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
    }
}