using HelpDeskMini.Services.DTOs.Requests;

namespace HelpDeskMini.Web.Models.Requests;

public class RequestsIndexViewModel
{
    public IReadOnlyList<RequestsIndexDto> Requests { get; set; } = new List<RequestsIndexDto>();
    public string? Search { get; set; }
    public string? Status { get; set; }
}
