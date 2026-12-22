using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notes.API.Data;
using Notes.API.DTOs;
using Notes.API.Models.entities;
using Notes.API.Services;

namespace Notes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly INotesService _notesService;

        public NotesController(INotesService notesService)
        {
            _notesService = notesService;
        }

        [HttpGet]
        public async Task<ActionResult<List<NoteResponseDto>>> GetAllNotes()
        {
            var notes = await _notesService.GetAllNotesAsync();
            return Ok(notes);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<NoteResponseDto>> GetNoteById(Guid id)
        {
            var note = await _notesService.GetNoteByIdAsync(id);
            if (note == null)
            {
                return NotFound();
            }
            return Ok(note);
        }

        [HttpPost]
        public async Task<ActionResult<NoteResponseDto>> AddNote([FromBody] CreateNoteDto createNoteDto)
        {
            var createdNote = await _notesService.AddNoteAsync(createNoteDto);
            return CreatedAtAction(nameof(GetNoteById), new { id = createdNote.Id }, createdNote);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<NoteResponseDto>> UpdateNote(Guid id, [FromBody] CreateNoteDto updateNoteDto)
        {
            var updatedNote = await _notesService.UpdateNoteAsync(id, updateNoteDto);
            if (updatedNote == null)
            {
                return NotFound();
            }
            return Ok(updatedNote);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<bool>> DeleteNote(Guid id)
        {
            var success = await _notesService.DeleteNoteAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return Ok(true);
        }

    }
}