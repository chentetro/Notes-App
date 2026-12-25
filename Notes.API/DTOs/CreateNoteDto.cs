using System.ComponentModel.DataAnnotations;

namespace Notes.API.DTOs
{
    public class CreateNoteDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
    }
}
