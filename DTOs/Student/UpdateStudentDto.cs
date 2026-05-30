using System.ComponentModel.DataAnnotations;

namespace school.DTOs.Student
{
    public class UpdateStudentDto
    {
        [Required]
        public string StudentName { get; set; }

        [StringLength(11)]
        public string StudentPhone { get; set; }

        [StringLength(11)]
        public string ParentPhone { get; set; }
    }
}