using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.MeetingAttendee;
using OperationsManager.Api.Application.Interfaces.Services;

namespace OperationsManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeetingAttendeeController : ControllerBase
{
    private readonly IMeetingAttendeeService _attendeeService;

    public MeetingAttendeeController(
        IMeetingAttendeeService attendeeService)
    {
        _attendeeService = attendeeService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _attendeeService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _attendeeService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(MeetingAttendeeDto dto)
    {
        await _attendeeService.CreateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _attendeeService.DeleteAsync(id);
        return NoContent();
    }

    #endregion

    #region Filter

    [HttpGet("meeting/{meetingId}")]
    public async Task<IActionResult> GetByMeetingId(int meetingId)
    {
        return Ok(await _attendeeService.GetByMeetingIdAsync(meetingId));
    }

    #endregion

    #region Rules

    [HttpPost("{id}/accept")]
    public async Task<IActionResult> Accept(int id)
    {
        await _attendeeService.AcceptAsync(id);
        return NoContent();
    }

    [HttpPost("{id}/decline")]
    public async Task<IActionResult> Decline(int id)
    {
        await _attendeeService.DeclineAsync(id);
        return NoContent();
    }

    #endregion
}