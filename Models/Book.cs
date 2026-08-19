// Models/Book.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LibraryCatalog.Validation;

namespace LibraryCatalog.Models;

public class Book
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [MaxCurrentYear]
    public int PublishedYear { get; set; }

    [StringLength(50)]
    public string? Genre { get; set; }
    
    public int AuthorId { get; set; }
    
    //nuk implementohet ne db vetem ne kode
    [NotMapped]
    public string? AuthorName { get; set; }
    
    public Author? Author { get; set; }
    
    public DateTime CreatedAt  { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    
    public bool IsDeleted { get; set; } =  false;
}