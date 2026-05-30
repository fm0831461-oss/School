using school.Models;
public class IncidentUpdateDto
{
    public string? Description { get; set; }
    public Severity? Severity { get; set; }
    public string? Status { get; set; }
    public DateTime? Date { get; set; }
    public int? StudentId { get; set; }
    public int? TeacherId { get; set; }
}