using Notes.API.DTOs;

namespace Notes.API.Services
{
    public interface INotesService
    {
        Task<List<NoteResponseDto>> GetAllNotesAsync();
        Task<NoteResponseDto?> GetNoteByIdAsync(Guid id);
        Task<NoteResponseDto> AddNoteAsync(CreateNoteDto dto);
        Task<NoteResponseDto?> UpdateNoteAsync(Guid id, CreateNoteDto dto);
        Task<bool> DeleteNoteAsync(Guid id);
    }
}
