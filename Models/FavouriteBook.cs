using LibraryCatalog.Data;

namespace LibraryCatalog.Models;

public class FavouriteBook
{
    public int Id { get; set; }
    
    public int BookId { get; set; }
    
    public string UserId { get; set; } 
    
    public DateTime CreatedAt { get; set; } =  DateTime.UtcNow;
    
    public Book? Book { get; set; }
    
    public ApplicationUser? AplplicationUser { get; set; }
}