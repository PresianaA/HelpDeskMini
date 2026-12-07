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
    Task AddAsync(HelpRequest request);
    Task UpdateAsync(HelpRequest request);
    Task DeleteAsync(int id);
}
