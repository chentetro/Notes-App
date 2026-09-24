namespace Notes.API.DTOs
{
    public class NoteResponseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsVisible { get; set; }
        public Guid Id { get; set; }
    }
}
