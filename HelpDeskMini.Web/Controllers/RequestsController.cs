using AutoMapper;
using HelpDeskMini.Data.Entities;
using HelpDeskMini.Services.DTOs.Requests;
using HelpDeskMini.Services.Interfaces;
using HelpDeskMini.Web.Models.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HelpDeskMini.Web.Controllers;

public class RequestsController : Controller
{
    private readonly IHelpRequestService _service;
    private readonly IMapper _mapper;

    public RequestsController(IHelpRequestService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(string? search, string? status)
    {
        var vm = new RequestsIndexViewModel
        {
            Requests = await _service.GetAllAsync(search, status),
            Search = search,
            Status = status
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var request = await _service.GetByIdAsync(id);
        return request is null ? NotFound() : View(request);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadSelectionsAsync();
        return View(new RequestsCreateViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(RequestsCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectionsAsync(model.DepartmentId, model.TechnicianId);
            return View(model);
        }

        if (await _service.ExistsActiveRequestAsync(model.Title, model.Cabinet))
        {
            ModelState.AddModelError(
                string.Empty,
                "Вече съществува активна заявка със същото заглавие за този кабинет.");
            await LoadSelectionsAsync(model.DepartmentId, model.TechnicianId);
            return View(model);
        }

        var dto = _mapper.Map<RequestsCreateDto>(model);
        await _service.CreateAsync(dto);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var request = await _service.GetByIdAsync(id);
        if (request is null) return NotFound();
        await LoadSelectionsAsync(request.DepartmentId, request.TechnicianId);
        return View(request);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, HelpRequest request)
    {
        if (id != request.Id) return NotFound();
        ValidateChoices(request);
        if (!ModelState.IsValid)
        {
            await LoadSelectionsAsync(request.DepartmentId, request.TechnicianId);
            return View(request);
        }

        var existing = await _service.GetByIdAsync(id);
        if (existing is null) return NotFound();
        existing.Title = request.Title;
        existing.Cabinet = request.Cabinet;
        existing.Description = request.Description;
        existing.Priority = request.Priority;
        existing.Status = request.Status;
        existing.DepartmentId = request.DepartmentId;
        existing.TechnicianId = request.TechnicianId;
        await _service.UpdateAsync(existing);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var request = await _service.GetByIdAsync(id);
        return request is null ? NotFound() : View(request);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectionsAsync(int? departmentId = null, int? technicianId = null)
    {
        ViewBag.Departments = new SelectList(await _service.GetDepartmentsAsync(), "Id", "Name", departmentId);
        ViewBag.Technicians = new SelectList(await _service.GetTechniciansAsync(), "Id", "Name", technicianId);
    }

    private void ValidateChoices(HelpRequest request)
    {
        if (request.Priority is not ("Нисък" or "Среден" or "Висок"))
            ModelState.AddModelError(nameof(request.Priority), "Изберете валиден приоритет.");
        if (request.Status is not ("Нова" or "В процес" or "Решена"))
            ModelState.AddModelError(nameof(request.Status), "Изберете валиден статус.");
    }
}
