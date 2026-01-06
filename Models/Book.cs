using System.ComponentModel.DataAnnotations;

namespace LibraryOnline.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = null!;

    [Range(0, int.MaxValue)]
    public int Year { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public List<Copy> Copies { get; set; } = new();
}