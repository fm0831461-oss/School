using school.DTOs.Incident;

namespace school.DTOs.Student
{
    public class StudentWithIncidentsDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string Code { get; set; }
        public string StudentPhone { get; set; }
        public string ParentPhone { get; set; }

        public List<IncidentDto> Incidents { get; set; }
    }
}