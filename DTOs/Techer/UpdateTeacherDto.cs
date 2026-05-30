using System.ComponentModel.DataAnnotations;

namespace school.DTOs.Teacher
{
    public class UpdateTeacherDto
    {
        [Required]
        public string TeacherName { get; set; }

        [Required]
        public string Subject { get; set; }

        [StringLength(11)]
        public string Phone { get; set; }
    }
}