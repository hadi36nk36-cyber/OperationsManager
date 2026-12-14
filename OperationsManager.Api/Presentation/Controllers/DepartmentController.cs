using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.Department;
using OperationsManager.Api.Application.Interfaces.Services;

namespace OperationsManager.Api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,DepartmentManager")]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isActive = true)
    {
        var departments = await _departmentService.GetAllAsync(isActive);

        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var department = await _departmentService.GetByIdAsync(id);

        return Ok(department);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DepartmentDto dto)
    {
        var id = await _departmentService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] DepartmentDto dto)
    {
        await _departmentService.UpdateAsync(dto);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _departmentService.DeleteAsync(id);

        return NoContent();
    }

    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _departmentService.ActivateAsync(id);

        return NoContent();
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _departmentService.DeactivateAsync(id);

        return NoContent();
    }

    #endregion

    #region Search

    [HttpGet("search/name")]
    public async Task<IActionResult> SearchByName(
        [FromQuery] string name,
        [FromQuery] bool isActive = true)
    {
        var departments = await _departmentService.SearchByNameAsync(name, isActive);

        return Ok(departments);
    }

    #endregion

    #region Filter

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var departments = await _departmentService.FilterByCreatedAtAsync(fromDate, toDate, isActive);

        return Ok(departments);
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var departments = await _departmentService.FilterByUpdatedAtAsync(fromDate, toDate, isActive);

        return Ok(departments);
    }

    #endregion
}