using System.ComponentModel.DataAnnotations;
using LibraryCatalog.Validation;

namespace LibraryCatalog.Models.AuthorDTO;

public class CreateAuthorDto
{
    
    [Required, StringLength(100), UniqueName]
    public string Name { get; set; } = string.Empty;
    
}