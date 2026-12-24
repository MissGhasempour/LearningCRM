#region Customer Note HTTP Endpoints
using LearningCRM.Application.CustomerNotes.DTOs;
using LearningCRM.Application.CustomerNotes.Interfaces;
using LearningCRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LearningCRM.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/customers/{customerId:int}/notes")]
public class CustomerNotesController(ICustomerNoteService noteService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CustomerNote>>> GetAll(int customerId,
        CancellationToken cancellationToken = default)
    {
        var result = await noteService.GetAllAsync(customerId, cancellationToken);

        if (!result.CustomerExists)
            return NotFound("مشتری پیدا نشد.");

        return Ok(result.Notes);
    }

    [HttpGet("{noteId:int}")]
    public async Task<ActionResult<CustomerNote>> GetById(
        int noteId, int customerId, CancellationToken cancellationToken = default)
    {
        var note = await noteService.GetByIdAsync(customerId, noteId, cancellationToken);

        if (note is null)
            return NotFound(" یادداشت پیدا نشد.");

        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerNote>> Create(int customerId,
        [FromBody] CreateCustomerNoteRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await noteService.CreateAsync(customerId, request, cancellationToken);

        switch (result.Status)
        {
            case CustomerNoteWriteStatus.CustomerNotFound:
                return NotFound("مشتری پیدا نشد.");
            case CustomerNoteWriteStatus.InvalidText:
                return BadRequest(new { message = "متن یادداشت الزامی هست." });
            case CustomerNoteWriteStatus.Success:
                var note = result.Note
                    ?? throw new InvalidOperationException("Missing created customer note.");

                return CreatedAtAction(nameof(GetById),
                    new { customerId, noteId = note.Id }, note);
            default:
                throw new InvalidOperationException("Unexpected customer note creation result.");
        }
    }

    [HttpDelete("{noteId:int}")]
    public async Task<ActionResult> Delete(int customerId, int noteId,
        CancellationToken cancellationToken = default)
    {
        if (!await noteService.DeleteAsync(customerId, noteId, cancellationToken))
            return NotFound(new { message = "یادداشت پیدا نشد." });

        return NoContent();
    }

    [HttpPut("{noteId:int}")]
    public async Task<ActionResult<CustomerNote>> Update(int customerId, int noteId,
        [FromBody] UpdateCustomerNoteRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await noteService.UpdateAsync(customerId, noteId, request, cancellationToken);

        return result.Status switch
        {
            CustomerNoteWriteStatus.NoteNotFound =>
                NotFound(new { message = "یادداشت پیدا نشد." }),
            CustomerNoteWriteStatus.InvalidText =>
                BadRequest(new { message = "متن یادداشت الزامی هست." }),
            CustomerNoteWriteStatus.Success => Ok(result.Note),
            _ => throw new InvalidOperationException("Unexpected customer note update result.")
        };
    }
}
#endregion
