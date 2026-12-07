using HelpDeskMini.Data.Entities;
using HelpDeskMini.Services.DTOs.Common;
using HelpDeskMini.Services.DTOs.Requests;

namespace HelpDeskMini.Services.Interfaces;

public interface IHelpRequestService
{
    Task<List<RequestsIndexDto>> GetAllAsync(string? search, string? status);
    Task<HelpRequest?> GetByIdAsync(int id);
    Task<List<SelectOptionDto>> GetDepartmentsAsync();
    Task<List<SelectOptionDto>> GetTechniciansAsync();
    Task CreateAsync(RequestsCreateDto dto);
    Task<bool> ExistsActiveRequestAsync(string title, string cabinet);
    Task UpdateAsync(HelpRequest request);
    Task DeleteAsync(int id);
}
