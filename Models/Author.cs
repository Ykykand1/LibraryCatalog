// Models/Author.cs
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryCatalog.Models;

public class Author
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Book> Books { get; set; } = new List<Book>();
    
    public DateTime CreatedAt  { get; set; }
    
    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; } = false;
}