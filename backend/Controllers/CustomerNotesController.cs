using LearningCRM.Application.Customers.DTOs;
using LearningCRM.Infrastructure.Persistence;
using LearningCRM.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


namespace LearningCRM.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/customers/{customerId:int}/notes")]
    public class CustomerNotesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CustomerNotesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomerNote>>> GetAll(int customerId)
        {
            var customerExists = await _db.Customers.AnyAsync(customer => customer.Id == customerId);

            if (!customerExists) 
            {
                return NotFound("مشتری پیدا نشد.");
            }

            var notes = await _db.CustomerNotes.AsNoTracking()
                .Where(notes => notes.CustomerId == customerId)
                .OrderByDescending(notes => notes.CreatedAt)
                .ThenByDescending(notes => notes.Id).ToListAsync();

            return Ok(notes); 
        }

        [HttpGet("{noteId:int}")]
        public async Task<ActionResult<CustomerNote>> GetById(int noteId,
            int customerId)
        {
            var note = await _db.CustomerNotes.AsNoTracking().FirstOrDefaultAsync(note => note.Id == noteId && note.CustomerId == customerId);

            if (note == null)
            {
                return NotFound(" یادداشت پیدا نشد.");
            }

            return Ok(note);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerNote>> Create(int customerId, [FromBody] CreateCustomerNoteRequest request)
        {
            var customerExists = await _db.Customers.AnyAsync(customer => customer.Id == customerId);

            if (!customerExists) 
            {
                return NotFound("مشتری پیدا نشد.");
            }

            var text = request.Text.Trim();

            if (string.IsNullOrEmpty(text)) 
            { 
                return BadRequest(new { message = "متن یادداشت الزامی هست."});
            }

            var note = new CustomerNote { CustomerId = customerId, Text = text, CreatedAt = DateTimeOffset.UtcNow };

            _db.CustomerNotes.Add(note);    

            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new
            {
                customerId,
                noteId = note.Id

            }, note);
        }

        [HttpDelete("{noteId:int}")]
        public async Task<ActionResult> Delete(int customerId, int noteId)
        {
            var note = await _db.CustomerNotes.FirstOrDefaultAsync(note => note.Id == noteId && note.CustomerId == customerId);
            if (note == null) {
                return NotFound(new{
                    message = "یادداشت پیدا نشد."
                });
            }

            _db.CustomerNotes.Remove(note);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{noteId:int}")]
        public async Task<ActionResult<CustomerNote>> Update(int customerId, int noteId, [FromBody] UpdateCustomerNoteRequest request)
        {
            var note = await _db.CustomerNotes.FirstOrDefaultAsync(note => note.CustomerId == customerId && note.Id == noteId);
            if (note == null) {
                return NotFound(new
                {
                    message = "یادداشت پیدا نشد."
                });
            }

            var text = request.Text.Trim();

            if (string.IsNullOrWhiteSpace(text)) {
                return BadRequest(new
                {
                    message = "متن یادداشت الزامی هست."
                });
            }

            note.Text = text;

            await _db.SaveChangesAsync();

            return Ok(note);

        }
    }
}
