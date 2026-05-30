using System.ComponentModel.DataAnnotations;

namespace school.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public string StudentName { get; set; }

        [Required]
        [StringLength(6)]
        public string Code { get; set; }

        [Required]
        [StringLength(11)]
        public string StudentPhone { get; set; }

        [Required]
        [StringLength(11)]
        public string ParentPhone { get; set; }

        public List<Incident>? Incidents { get; set; }
    }
}