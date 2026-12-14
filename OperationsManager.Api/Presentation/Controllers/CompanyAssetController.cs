using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.CompanyAsset;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,DepartmentManager")]
public class CompanyAssetController : ControllerBase
{
    private readonly ICompanyAssetService _companyAssetService;

    public CompanyAssetController(ICompanyAssetService companyAssetService)
    {
        _companyAssetService = companyAssetService;
    }

    #region CRUD
    [HttpGet]
    public async Task<IActionResult> GetAll(bool isActive)
    {
        return Ok(await _companyAssetService.GetAllAsync(isActive));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _companyAssetService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CompanyAssetDto dto)
    {
        await _companyAssetService.CreateAsync(dto);
        return NoContent();
    }

    [HttpPut]
    public async Task<IActionResult> Update(CompanyAssetDto dto)
    {
        await _companyAssetService.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _companyAssetService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _companyAssetService.ActivateAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _companyAssetService.DeactivateAsync(id);
        return NoContent();
    }
    #endregion

    #region Search
    [HttpGet("search/code")]
    public async Task<IActionResult> SearchByAssetCode(string assetCode)
    {
        return Ok(await _companyAssetService.SearchByAssetCodeAsync(assetCode));
    }

    [HttpGet("search/name")]
    public async Task<IActionResult> SearchByName(string name)
    {
        return Ok(await _companyAssetService.SearchByNameAsync(name));
    }

    [HttpGet("search/employee/{employeeId}")]
    public async Task<IActionResult> SearchByAssignedToId(int employeeId)
    {
        return Ok(await _companyAssetService.SearchByAssignedToIdAsync(employeeId));
    }
    #endregion

    #region Filter
    [HttpGet("filter/status")]
    public async Task<IActionResult> FilterByStatus(CompanyAssetStatus status)
    {
        return Ok(await _companyAssetService.FilterByStatusAsync(status));
    }

    [HttpGet("filter/assigned-date")]
    public async Task<IActionResult> FilterByAssignedDate(DateOnly date)
    {
        return Ok(await _companyAssetService.FilterByAssignedDateAsync(date));
    }

    [HttpGet("filter/returned-date")]
    public async Task<IActionResult> FilterByReturnedDate(DateOnly date)
    {
        return Ok(await _companyAssetService.FilterByReturnedDateAsync(date));
    }

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt(DateTime fromDate, DateTime toDate)
    {
        return Ok(await _companyAssetService.FilterByCreatedAtAsync(fromDate, toDate));
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt(DateTime fromDate, DateTime toDate)
    {
        return Ok(await _companyAssetService.FilterByUpdatedAtAsync(fromDate, toDate));
    }
    #endregion

    #region Rules
    [HttpPost("{id}/assign")]
    public async Task<IActionResult> Assign(int id, [FromQuery] int employeeId)
    {
        await _companyAssetService.AssignAsync(id, employeeId);
        return NoContent();
    }

    [HttpPost("{id}/return")]
    public async Task<IActionResult> Return(int id, [FromBody] CompanyAssetStatus status)
    {
        await _companyAssetService.ReturnAsync(id, status);
        return NoContent();
    }
    #endregion
}