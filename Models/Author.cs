using System.ComponentModel.DataAnnotations;

namespace LibraryOnline.Models;

public class Author
{
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    public List<Book> Books { get; set; } = new();
}