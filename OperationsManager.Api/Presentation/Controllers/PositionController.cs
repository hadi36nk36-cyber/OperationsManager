using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.Position;
using OperationsManager.Api.Application.Interfaces.Services;

namespace OperationsManager.Api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PositionController : ControllerBase
{
    private readonly IPositionService _positionService;

    public PositionController(IPositionService positionService)
    {
        _positionService = positionService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isActive = true)
    {
        var positions = await _positionService.GetAllAsync(isActive);

        return Ok(positions);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var position = await _positionService.GetByIdAsync(id);

        return Ok(position);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Create([FromBody] PositionDto dto)
    {
        var id = await _positionService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Update([FromBody] PositionDto dto)
    {
        await _positionService.UpdateAsync(dto);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _positionService.DeleteAsync(id);

        return NoContent();
    }

    [HttpPatch("{id:int}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Activate(int id)
    {
        await _positionService.ActivateAsync(id);

        return NoContent();
    }

    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _positionService.DeactivateAsync(id);

        return NoContent();
    }

    #endregion

    #region Search

    [HttpGet("search/title")]
    public async Task<IActionResult> SearchByTitle(
        [FromQuery] string title,
        [FromQuery] bool isActive = true)
    {
        var positions = await _positionService.SearchByTitleAsync(title, isActive);

        return Ok(positions);
    }

    #endregion

    #region Filter

    [HttpGet("filter/department/{departmentId:int}")]
    public async Task<IActionResult> FilterByDepartmentId(
        int departmentId,
        [FromQuery] bool isActive = true)
    {
        var positions = await _positionService.FilterByDepartmentIdAsync(
            departmentId, isActive);

        return Ok(positions);
    }

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var positions = await _positionService.FilterByCreatedAtAsync(
            fromDate, toDate, isActive);

        return Ok(positions);
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var positions = await _positionService.FilterByUpdatedAtAsync(
            fromDate, toDate, isActive);

        return Ok(positions);
    }

    #endregion
}