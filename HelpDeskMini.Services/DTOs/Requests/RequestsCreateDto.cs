namespace HelpDeskMini.Services.DTOs.Requests;

public class RequestsCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string Cabinet { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public int? TechnicianId { get; set; }
}
