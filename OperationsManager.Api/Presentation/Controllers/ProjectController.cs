using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.Project;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isActive)
    {
        var projects = await _projectService.GetAllAsync(isActive);

        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _projectService.GetByIdAsync(id);

        return Ok(project);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Create(ProjectDto dto)
    {
        var id = await _projectService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Update(ProjectDto dto)
    {
        await _projectService.UpdateAsync(dto);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _projectService.DeleteAsync(id);

        return NoContent();
    }

    [HttpPatch("{id}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Activate(int id)
    {
        await _projectService.ActivateAsync(id);

        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _projectService.DeactivateAsync(id);

        return NoContent();
    }

    #endregion

    #region Search

    [HttpGet("search/project-code")]
    public async Task<IActionResult> SearchByProjectCode(
        [FromQuery] string projectCode,
        [FromQuery] bool isActive)
    {
        var project = await _projectService.SearchByProjectCodeAsync(projectCode, isActive);

        return Ok(project);
    }

    [HttpGet("search/name")]
    public async Task<IActionResult> SearchByName(
        [FromQuery] string name,
        [FromQuery] bool isActive)
    {
        var projects = await _projectService.SearchByNameAsync(name, isActive);

        return Ok(projects);
    }

    [HttpGet("search/project-manager")]
    public async Task<IActionResult> SearchByProjectManagerId(
        [FromQuery] int projectManagerId,
        [FromQuery] bool isActive)
    {
        var projects = await _projectService.SearchByProjectManagerIdAsync(projectManagerId, isActive);

        return Ok(projects);
    }

    #endregion

    #region Filter

    [HttpGet("filter/status")]
    public async Task<IActionResult> FilterByStatus(
        [FromQuery] ProjectStatus status,
        [FromQuery] bool isActive)
    {
        var projects = await _projectService.FilterByStatusAsync(status, isActive);

        return Ok(projects);
    }

    [HttpGet("filter/start-date")]
    public async Task<IActionResult> FilterByStartDate(
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        [FromQuery] bool isActive)
    {
        var projects = await _projectService.FilterByStartDateAsync(fromDate, toDate, isActive);

        return Ok(projects);
    }

    [HttpGet("filter/end-date")]
    public async Task<IActionResult> FilterByEndDate(
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        [FromQuery] bool isActive)
    {
        var projects = await _projectService.FilterByEndDateAsync(fromDate, toDate, isActive);

        return Ok(projects);
    }

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive)
    {
        var projects = await _projectService.FilterByCreatedAtAsync(fromDate, toDate, isActive);

        return Ok(projects);
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive)
    {
        var projects = await _projectService.FilterByUpdatedAtAsync(fromDate, toDate, isActive);

        return Ok(projects);
    }

    #endregion
}