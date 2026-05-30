using System.ComponentModel.DataAnnotations;

namespace school.DTOs.Student
{
    public class CreateStudentDto
    {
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
    }
}