namespace FileManagement.Application.DTOs
{
    public class RenameRequestDto
    {
        public Guid Id { get; set; }
        public string NewName { get; set; } = string.Empty;
    }
}
