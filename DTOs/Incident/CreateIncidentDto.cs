using System.ComponentModel.DataAnnotations;
using school.Models;

namespace school.DTOs.Incident
{
    public class CreateIncidentDto
    {
        [Required]
        [StringLength(200)]
        public string Description { get; set; }

        [Required]
        public Severity Severity { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int TeacherId { get; set; }
        
    }
}