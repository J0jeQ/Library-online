using System.ComponentModel.DataAnnotations;

namespace LibraryOnline.DTO;

public class BookCreateDto
{
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = null!;

    [Range(0, int.MaxValue, ErrorMessage = "Year cannot be negative")]
    public int Year { get; set; }

    public int AuthorId { get; set; }
}