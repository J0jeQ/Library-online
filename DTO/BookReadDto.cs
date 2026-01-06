namespace LibraryOnline.DTO;

public class BookReadDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int Year { get; set; }
    public AuthorDto Author { get; set; } = null!;
}