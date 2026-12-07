using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.Meeting;
using OperationsManager.Api.Application.Interfaces.Services;

namespace OperationsManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeetingController : ControllerBase
{
    private readonly IMeetingService _meetingService;

    public MeetingController(IMeetingService meetingService)
    {
        _meetingService = meetingService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isActive)
    {
        return Ok(await _meetingService.GetAllAsync(isActive));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _meetingService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MeetingDto dto)
    {
        await _meetingService.CreateAsync(dto);
        return Ok("جلسه با موفقیت ثبت شد.");
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] MeetingDto dto)
    {
        await _meetingService.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _meetingService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _meetingService.ActivateAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _meetingService.DeactivateAsync(id);
        return NoContent();
    }

    #endregion

    #region Search

    [HttpGet("search/title")]
    public async Task<IActionResult> SearchByTitle([FromQuery] string title)
    {
        return Ok(await _meetingService.SearchByTitleAsync(title));
    }

    #endregion

    #region Filter

    [HttpGet("filter/scheduled-at")]
    public async Task<IActionResult> FilterByScheduledAt([FromQuery] DateTime scheduledAt)
    {
        return Ok(await _meetingService.FilterByScheduledAtAsync(scheduledAt));
    }

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt([FromQuery] DateTime createdAt)
    {
        return Ok(await _meetingService.FilterByCreatedAtAsync(createdAt));
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt([FromQuery] DateTime updatedAt)
    {
        return Ok(await _meetingService.FilterByUpdatedAtAsync(updatedAt));
    }

    #endregion
}