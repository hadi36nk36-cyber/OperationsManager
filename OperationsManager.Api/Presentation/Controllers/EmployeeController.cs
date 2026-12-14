using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.Employee;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,DepartmentManager")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isActive = true)
    {
        var employees = await _employeeService.GetAllAsync(isActive);
        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        return Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EmployeeDto dto)
    {
        var id = await _employeeService.CreateAsync(dto);
        return Ok(new { Id = id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] EmployeeDto dto)
    {
        dto.Id = id;

        await _employeeService.UpdateAsync(dto);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _employeeService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Activate(int id)
    {
        await _employeeService.ActivateAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _employeeService.DeactivateAsync(id);
        return NoContent();
    }

    #endregion

    #region Search

    [HttpGet("search/personnel-code")]
    public async Task<IActionResult> SearchByPersonnelCode(
        [FromQuery] string personnelCode,
        [FromQuery] bool isActive = true)
    {
        var employee = await _employeeService.SearchByPersonnelCodeAsync(personnelCode, isActive);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpGet("search/national-code")]
    public async Task<IActionResult> SearchByNationalCode(
        [FromQuery] string nationalCode,
        [FromQuery] bool isActive = true)
    {
        if (!NationalCode.IsValid(nationalCode))
            return BadRequest("کد ملی وارد شده معتبر نیست.");

        var employee = await _employeeService.SearchByNationalCodeAsync(
            new NationalCode(nationalCode), isActive);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpGet("search/last-name")]
    public async Task<IActionResult> SearchByLastName(
        [FromQuery] string lastName,
        [FromQuery] bool isActive = true)
    {
        var employees = await _employeeService.SearchByLastNameAsync(lastName, isActive);
        return Ok(employees);
    }

    #endregion

    #region Filter

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var employees = await _employeeService.FilterByCreatedAtAsync(fromDate, toDate, isActive);
        return Ok(employees);
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var employees = await _employeeService.FilterByUpdatedAtAsync(fromDate, toDate, isActive);
        return Ok(employees);
    }

    #endregion
}