using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace LibraryOnline.DTO;

public class BookUpdateDto
{
    public JsonElement? Id { get; set; }

    [Required]
    public string Title { get; set; } = null!;

    [Range(0, int.MaxValue, ErrorMessage = "Year cannot be negative")]
    public int Year { get; set; }

    public int AuthorId { get; set; }
}

