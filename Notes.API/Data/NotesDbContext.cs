using Microsoft.EntityFrameworkCore;
using Notes.API.Models.entities;

namespace Notes.API.Data
{
    public class NotesDbContext : DbContext
    {
        public NotesDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Note> Notes { get; set; }//הגדרת טבלה בשם NOTES שכל שורה בה היא מסוג NOTE
    }
}
