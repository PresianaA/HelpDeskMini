namespace HelpDeskMini.Services.DTOs.Requests;

public class RequestsIndexDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Cabinet { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public string? TechnicianName { get; set; }
}
