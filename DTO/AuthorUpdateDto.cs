using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace LibraryOnline.DTO;

public class AuthorUpdateDto
{
    public JsonElement? Id { get; set; }

    [Required]
    public string First_name { get; set; } = null!;

    [Required]
    public string Last_name { get; set; } = null!;
}

