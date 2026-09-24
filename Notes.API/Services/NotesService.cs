using Notes.API.Data;
using Notes.API.DTOs;
using Notes.API.Models.entities;
using Microsoft.EntityFrameworkCore;

namespace Notes.API.Services
{
    public class NotesService : INotesService
    {
        private readonly NotesDbContext _context;

        public NotesService(NotesDbContext context)
        {
            _context = context;
        }

        public async Task<List<NoteResponseDto>> GetAllNotesAsync()
        {
            return await _context.Notes
                .Select(n => new NoteResponseDto
                {
                    Id= n.Id,
                    Title = n.Title,
                    Description = n.Description,
                    IsVisible = n.IsVisible
                })
                .ToListAsync();
        }

        public async Task<NoteResponseDto?> GetNoteByIdAsync(Guid id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return null;

            return new NoteResponseDto
            {
                Id = note.Id,
                Title = note.Title,
                Description = note.Description,
                IsVisible = note.IsVisible
            };
        }

        public async Task<NoteResponseDto> AddNoteAsync(CreateNoteDto dto)
        {
            var note = new Note
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                IsVisible = dto.IsVisible
            };

            await _context.Notes.AddAsync(note);
            await _context.SaveChangesAsync();

            return new NoteResponseDto
            {
                Id = note.Id,
                Title = note.Title,
                Description = note.Description,
                IsVisible = note.IsVisible
            };
        }

        public async Task<NoteResponseDto?> UpdateNoteAsync(Guid id, CreateNoteDto dto)
        {
            var existingNote = await _context.Notes.FindAsync(id);
            if (existingNote == null) return null;

            existingNote.Title = dto.Title;
            existingNote.Description = dto.Description;
            existingNote.IsVisible = dto.IsVisible;

            await _context.SaveChangesAsync();

            return new NoteResponseDto
            {
                Id = existingNote.Id,
                Title = existingNote.Title,
                Description = existingNote.Description,
                IsVisible = existingNote.IsVisible
            };
        }

        public async Task<bool> DeleteNoteAsync(Guid id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return false;

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}