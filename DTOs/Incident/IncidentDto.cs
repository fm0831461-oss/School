using school.Models;
namespace school.DTOs.Incident
{
    public class IncidentDto
    {
        public int IncidentId { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
        // public string Severity { get; set; }
         public Severity Severity { get; set; } 
    }
}