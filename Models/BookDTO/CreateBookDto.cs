using System.ComponentModel.DataAnnotations;
using LibraryCatalog.Validation;

namespace LibraryCatalog.Models.BookDTO;

public class CreateBookDto
{
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [MaxCurrentYear]
    public int PublishedYear { get; set; }

    [StringLength(50)]
    public string? Genre { get; set; }

    [Required]
    public string AuthorName { get; set; } = string.Empty;
}