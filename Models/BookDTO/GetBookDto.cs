using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LibraryCatalog.Validation;

namespace LibraryCatalog.Models.BookDTO;

public class GetBookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public string? Genre { get; set; }
    public string? AuthorName { get; set; } 
    public DateTime CreatedAt  { get; set; }
    public DateTime UpdatedAt { get; set; }
    
}