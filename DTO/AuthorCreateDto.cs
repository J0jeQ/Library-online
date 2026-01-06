using System.ComponentModel.DataAnnotations;

namespace LibraryOnline.DTO;

public class AuthorCreateDto
{
    [Required]
    public string First_name { get; set; } = null!;

    [Required]
    public string Last_name { get; set; } = null!;
}



