using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using OperationsManager.Api.Application.DTOs.LeaveRequest;
using OperationsManager.Api.Application.Interfaces.Services;

namespace OperationsManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveRequestController : ControllerBase
{
    private readonly ILeaveRequestService _leaveRequestService;

    public LeaveRequestController(ILeaveRequestService leaveRequestService)
    {
        _leaveRequestService = leaveRequestService;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    #region CRUD

    [HttpGet]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> GetAll()
    {
        var requests = await _leaveRequestService.GetAllAsync();
        return Ok(requests);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await _leaveRequestService.GetByIdAsync(id);
        return Ok(request);
    }

    [HttpPost]
    public async Task<IActionResult> Create(LeaveRequestDto dto)
    {
        await _leaveRequestService.CreateAsync(dto, CurrentUserId);
        return Ok("درخواست مرخصی با موفقیت ثبت شد.");
    }

    #endregion

    #region Search

    [HttpGet("search/code/{requestCode}")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> SearchByRequestCode(string requestCode)
    {
        var request = await _leaveRequestService.SearchByRequestCodeAsync(requestCode);
        return Ok(request);
    }

    [HttpGet("search/employee/{employeeId}")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> SearchByEmployeeId(int employeeId)
    {
        var requests = await _leaveRequestService.SearchByEmployeeIdAsync(employeeId);
        return Ok(requests);
    }

    #endregion

    #region Filter

    [HttpGet("filter/status/{status}")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> FilterByStatus(int status)
    {
        var requests = await _leaveRequestService.FilterByStatusAsync(status);
        return Ok(requests);
    }

    [HttpGet("filter/created")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> FilterByCreatedAt(
        DateTime fromDate,
        DateTime toDate)
    {
        var requests = await _leaveRequestService.FilterByCreatedAtAsync(fromDate, toDate);
        return Ok(requests);
    }

    [HttpGet("filter/updated")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> FilterByUpdatedAt(
        DateTime fromDate,
        DateTime toDate)
    {
        var requests = await _leaveRequestService.FilterByUpdatedAtAsync(fromDate, toDate);
        return Ok(requests);
    }

    #endregion

    #region Rules

    [HttpPost("{id}/accept")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Accept(int id)
    {
        await _leaveRequestService.AcceptAsync(id, CurrentUserId);
        return Ok("درخواست مرخصی تأیید شد.");
    }

    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Reject(int id, string? rejectionReason)
    {
        await _leaveRequestService.RejectAsync(
            id,
            CurrentUserId,
            rejectionReason);

        return Ok("درخواست مرخصی رد شد.");
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _leaveRequestService.CancelAsync(id, CurrentUserId);
        return Ok("درخواست مرخصی لغو شد.");
    }

    #endregion
}