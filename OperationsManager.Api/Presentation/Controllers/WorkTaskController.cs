using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using OperationsManager.Api.Application.DTOs.WorkTask;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkTaskController : ControllerBase
{
    private readonly IWorkTaskService _workTaskService;

    public WorkTaskController(IWorkTaskService workTaskService)
    {
        _workTaskService = workTaskService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.GetAllAsync(isActive);
        return Ok(tasks);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Create([FromBody] WorkTaskDto dto)
    {
        var id = await _workTaskService.CreateAsync(dto);
        return Ok(new { Id = id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] WorkTaskDto dto)
    {
        var currentUserId = GetCurrentUserId();

        dto.Id = id;

        await _workTaskService.UpdateAsync(dto, currentUserId);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Delete(int id)
    {
        await _workTaskService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/activate")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Activate(int id)
    {
        await _workTaskService.ActivateAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = nameof(Role.Admin))]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _workTaskService.DeactivateAsync(id);
        return NoContent();
    }

    #endregion

    #region Search

    [HttpGet("search/task-code")]
    public async Task<IActionResult> SearchByTaskCode(
        [FromQuery] string taskCode,
        [FromQuery] bool isActive = true)
    {
        var task = await _workTaskService.SearchByTaskCodeAsync(taskCode, isActive);

        if (task == null)
            return NotFound();

        return Ok(task);
    }

    [HttpGet("search/title")]
    public async Task<IActionResult> SearchByTitle(
        [FromQuery] string title,
        [FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.SearchByTitleAsync(title, isActive);
        return Ok(tasks);
    }

    [HttpGet("search/assignee/{assigneeId}")]
    public async Task<IActionResult> SearchByAssigneeId(
        int assigneeId,
        [FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.SearchByAssigneeIdAsync(assigneeId, isActive);
        return Ok(tasks);
    }

    [HttpGet("search/created-by/{createdById}")]
    public async Task<IActionResult> SearchByCreatedById(
        int createdById,
        [FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.SearchByCreatedByIdAsync(createdById, isActive);
        return Ok(tasks);
    }

    #endregion

    #region Filter

    [HttpGet("filter/priority/{priority}")]
    public async Task<IActionResult> FilterByPriority(
        TaskPriority priority,
        [FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.FilterByPriorityAsync(priority, isActive);
        return Ok(tasks);
    }

    [HttpGet("filter/status/{status}")]
    public async Task<IActionResult> FilterByStatus(
        TaskStatuss status,
        [FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.FilterByStatusAsync(status, isActive);
        return Ok(tasks);
    }

    [HttpGet("filter/completed-at")]
    public async Task<IActionResult> FilterByCompletedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.FilterByCompletedAtAsync(fromDate, toDate, isActive);
        return Ok(tasks);
    }

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.FilterByCreatedAtAsync(fromDate, toDate, isActive);
        return Ok(tasks);
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool isActive = true)
    {
        var tasks = await _workTaskService.FilterByUpdatedAtAsync(fromDate, toDate, isActive);
        return Ok(tasks);
    }

    #endregion

    #region Helpers

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var currentUserId))
            throw new UnauthorizedAccessException("شناسه کاربر معتبر نیست.");

        return currentUserId;
    }

    #endregion
}