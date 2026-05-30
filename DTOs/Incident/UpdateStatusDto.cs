using System.ComponentModel.DataAnnotations;

namespace school.DTOs.Incident
{
    public class UpdateIncidentStatusDto
    {
        [Required]
        public string Status { get; set; }
    }
}