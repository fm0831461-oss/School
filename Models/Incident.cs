using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace school.Models
{


    public enum Severity
    {
        Low,
        Medium,
        High
    }
    public class Incident
    {
        [Key]
        public int IncidentId { get; set; }

        [Required]
        [StringLength(200)]
        public string Description { get; set; }

        [Required]
        public Severity Severity { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        public Student? Student { get; set; }

        [ForeignKey("Teacher")]
        public int TeacherId { get; set; }

        public Teacher? Teacher { get; set; }
    }
}