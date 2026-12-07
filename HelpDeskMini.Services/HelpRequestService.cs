using HelpDeskMini.Data;
using HelpDeskMini.Data.Entities;
using HelpDeskMini.Services.DTOs.Common;
using HelpDeskMini.Services.DTOs.Requests;
using HelpDeskMini.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskMini.Services;

public class HelpRequestService : IHelpRequestService
{
    private readonly AppDbContext _context;

    public HelpRequestService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RequestsIndexDto>> GetAllAsync(string? search, string? status)
    {
        IQueryable<HelpRequest> query = _context.HelpRequests.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Title.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        return await query
            .OrderByDescending(x => x.Id)
            .Select(r => new RequestsIndexDto
            {
                Id = r.Id,
                Title = r.Title,
                Cabinet = r.Cabinet,
                Priority = r.Priority,
                Status = r.Status,
                DepartmentName = r.Department != null ? r.Department.Name : null,
                TechnicianName = r.Technician != null ? r.Technician.FullName : null
            })
            .ToListAsync();
    }

    public Task<HelpRequest?> GetByIdAsync(int id) => _context.HelpRequests
        .Include(x => x.Department)
        .Include(x => x.Technician)
        .FirstOrDefaultAsync(x => x.Id == id);

    public Task<List<SelectOptionDto>> GetDepartmentsAsync() =>
        _context.Departments
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(d => new SelectOptionDto
            {
                Id = d.Id,
                Name = d.Name
            })
            .ToListAsync();

    public Task<List<SelectOptionDto>> GetTechniciansAsync() =>
        _context.Technicians
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .Select(t => new SelectOptionDto
            {
                Id = t.Id,
                Name = t.FullName
            })
            .ToListAsync();

    public async Task CreateAsync(RequestsCreateDto dto)
    {
        var request = new HelpRequest
        {
            Title = dto.Title.Trim(),
            Cabinet = dto.Cabinet.Trim(),
            Description = dto.Description.Trim(),
            Priority = dto.Priority,
            Status = dto.Status,
            DepartmentId = dto.DepartmentId,
            TechnicianId = dto.TechnicianId
        };

        _context.HelpRequests.Add(request);
        await _context.SaveChangesAsync();
    }

    public Task<bool> ExistsActiveRequestAsync(string title, string cabinet)
    {
        var normalizedTitle = title.Trim();
        var normalizedCabinet = cabinet.Trim();

        return _context.HelpRequests.AnyAsync(r =>
            r.Title == normalizedTitle &&
            r.Cabinet == normalizedCabinet &&
            r.Status != "Решена");
    }

    public async Task UpdateAsync(HelpRequest request)
    {
        _context.HelpRequests.Update(request);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var request = await _context.HelpRequests.FindAsync(id);
        if (request is null) return;
        _context.HelpRequests.Remove(request);
        await _context.SaveChangesAsync();
    }
}
