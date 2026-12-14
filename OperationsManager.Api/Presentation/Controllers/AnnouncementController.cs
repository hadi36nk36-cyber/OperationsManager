
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.Announcement;
using OperationsManager.Api.Application.Interfaces.Services;

namespace OperationsManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,DepartmentManager")]
public class AnnouncementController : ControllerBase
{
    private readonly IAnnouncementService _announcementService;

    public AnnouncementController(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isActive = true)
    {
        var announcements = await _announcementService.GetAllAsync(isActive);
        return Ok(announcements);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var announcement = await _announcementService.GetByIdAsync(id);
        return Ok(announcement);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AnnouncementDto dto)
    {
        await _announcementService.CreateAsync(dto);
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AnnouncementDto dto)
    {
        if (id != dto.Id)
            return BadRequest("شناسه اطلاعیه با اطلاعات ارسالی مطابقت ندارد.");

        await _announcementService.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _announcementService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _announcementService.ActivateAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _announcementService.DeactivateAsync(id);
        return NoContent();
    }

    #endregion

    #region Search

    [HttpGet("search/code")]
    public async Task<IActionResult> SearchByAnnouncementCode([FromQuery] string announcementCode)
    {
        var announcements = await _announcementService.SearchByAnnouncementCodeAsync(announcementCode);
        return Ok(announcements);
    }

    [HttpGet("search/title")]
    public async Task<IActionResult> SearchByTitle([FromQuery] string title)
    {
        var announcements = await _announcementService.SearchByTitleAsync(title);
        return Ok(announcements);
    }

    #endregion

    #region Filter

    [HttpGet("filter/target-department")]
    public async Task<IActionResult> FilterByTargetDepartmentId([FromQuery] int? departmentId)
    {
        var announcements = await _announcementService.FilterByTargetDepartmentIdAsync(departmentId);
        return Ok(announcements);
    }

    [HttpGet("filter/publisher-department")]
    public async Task<IActionResult> FilterByDepartmentId([FromQuery] int departmentId)
    {
        var announcements = await _announcementService.FilterByDepartmentIdAsync(departmentId);
        return Ok(announcements);
    }

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var announcements = await _announcementService.FilterByCreatedAtAsync(startDate, endDate);
        return Ok(announcements);
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var announcements = await _announcementService.FilterByUpdatedAtAsync(startDate, endDate);
        return Ok(announcements);
    }

    #endregion
}
