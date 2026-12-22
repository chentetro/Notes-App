using Notes.API.Models.entities;

namespace Notes.API.Repositories
{
    public interface INotesRepository
    {
        Task<List<Note>> GetAllAsync();
        Task<Note?> GetByIdAsync(Guid id);
        Task AddAsync(Note note);
        void Delete(Note note);
        Task SaveChangesAsync();
    }
}
