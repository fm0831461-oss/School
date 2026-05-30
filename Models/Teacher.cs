using System.ComponentModel.DataAnnotations;

namespace school.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        [Required]
        public string TeacherName { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        [StringLength(11)]
        public string Phone { get; set; }
        [StringLength(100, MinimumLength = 4)]
        [Required]
        public string Password { get; set; }
       [EmailAddress]
        public string Email { get; set; }
        public List<Incident>? Incidents { get; set; }
    }
}