using Notes.API.DTOs;
using Notes.API.Models.entities;
using Notes.API.Repositories;

namespace Notes.API.Services
{
    public class NotesService : INotesService
    {
        private readonly INotesRepository _repository;

        public NotesService(INotesRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<NoteResponseDto>> GetAllNotesAsync()
        {
            var notes = await _repository.GetAllAsync();
            return notes.Select(n => new NoteResponseDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Description = n.Description,
                    IsVisible = n.IsVisible
                })
                .ToList();
        }

        public async Task<NoteResponseDto?> GetNoteByIdAsync(Guid id)
        {
            var note = await _repository.GetByIdAsync(id);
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
                IsVisible = true
            };

            await _repository.AddAsync(note);
            await _repository.SaveChangesAsync();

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
            var existingNote = await _repository.GetByIdAsync(id);
            if (existingNote == null) return null;

            existingNote.Title = dto.Title;
            existingNote.Description = dto.Description;

            await _repository.SaveChangesAsync();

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
            var note = await _repository.GetByIdAsync(id);
            if (note == null) return false;

            _repository.Delete(note);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}