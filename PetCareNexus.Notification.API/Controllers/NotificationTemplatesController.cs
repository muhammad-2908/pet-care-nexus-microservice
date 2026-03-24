// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using Microsoft.AspNetCore.Mvc;
using PetCareNexus.Notification.Application.DTOs;
using PetCareNexus.Notification.Application.Services;

namespace PetCareNexus.Notification.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class NotificationTemplatesController : ControllerBase
{
    private readonly INotificationTemplateService _service;
    private readonly ILogger<NotificationTemplatesController> _logger;

    public NotificationTemplatesController(INotificationTemplateService service, ILogger<NotificationTemplatesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationTemplateDto>>> GetAll()
    {
        var entities = await _service.GetAllAsync();
        return Ok(entities);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<NotificationTemplateDto>> GetById(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        return entity == null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    public async Task<ActionResult<NotificationTemplateDto>> Create([FromBody] CreateNotificationTemplateDto createDto)
    {
        try
        {
            var entity = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<NotificationTemplateDto>> Update(Guid id, [FromBody] UpdateNotificationTemplateDto updateDto)
    {
        try
        {
            var entity = await _service.UpdateAsync(id, updateDto);
            return Ok(entity);
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}
