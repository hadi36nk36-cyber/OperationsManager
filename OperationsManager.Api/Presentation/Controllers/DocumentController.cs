using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationsManager.Api.Application.DTOs.Document;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    #region CRUD

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isActive = true)
    {
        var documents = await _documentService.GetAllAsync(isActive);
        return Ok(documents);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var document = await _documentService.GetByIdAsync(id);
        return Ok(document);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Create([FromBody] DocumentDto dto)
    {
        await _documentService.CreateAsync(dto);
        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,DepartmentManager")]
    public async Task<IActionResult> Update(int id, [FromBody] DocumentDto dto)
    {
        if (id != dto.Id)
            return BadRequest("شناسه سند با اطلاعات ارسالی مطابقت ندارد.");

        await _documentService.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _documentService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Activate(int id)
    {
        await _documentService.ActivateAsync(id);
        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _documentService.DeactivateAsync(id);
        return NoContent();
    }

    #endregion

    #region Search

    [HttpGet("search/document-code")]
    public async Task<IActionResult> SearchByDocumentCode([FromQuery] string documentCode)
    {
        var documents = await _documentService.SearchByDocumentCodeAsync(documentCode);
        return Ok(documents);
    }

    [HttpGet("search/title")]
    public async Task<IActionResult> SearchByTitle([FromQuery] string title)
    {
        var documents = await _documentService.SearchByTitleAsync(title);
        return Ok(documents);
    }

    [HttpGet("search/file-path")]
    public async Task<IActionResult> SearchByFilePath([FromQuery] string filePath)
    {
        var documents = await _documentService.SearchByFilePathAsync(filePath);
        return Ok(documents);
    }

    #endregion

    #region Filter

    [HttpGet("filter/department")]
    public async Task<IActionResult> FilterByDepartmentId([FromQuery] int? departmentId)
    {
        var documents = await _documentService.FilterByDepartmentIdAsync(departmentId);
        return Ok(documents);
    }

    [HttpGet("filter/file-type")]
    public async Task<IActionResult> FilterByFileType([FromQuery] string fileType)
    {
        var documents = await _documentService.FilterByFileTypeAsync(fileType);
        return Ok(documents);
    }

    [HttpGet("filter/access-level")]
    public async Task<IActionResult> FilterByAccessLevel([FromQuery] AccessLevel accessLevel)
    {
        var documents = await _documentService.FilterByAccessLevelAsync(accessLevel);
        return Ok(documents);
    }

    [HttpGet("filter/created-at")]
    public async Task<IActionResult> FilterByCreatedAt(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var documents = await _documentService.FilterByCreatedAtAsync(startDate, endDate);
        return Ok(documents);
    }

    [HttpGet("filter/updated-at")]
    public async Task<IActionResult> FilterByUpdatedAt(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var documents = await _documentService.FilterByUpdatedAtAsync(startDate, endDate);
        return Ok(documents);
    }

    #endregion
}