using System.ComponentModel.DataAnnotations;

namespace school.DTOs.Teacher
{
    public class CreateTeacherDto
    {
        [Required]
        public string TeacherName { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        [StringLength(11)]
        public string Phone { get; set; }
    }
}