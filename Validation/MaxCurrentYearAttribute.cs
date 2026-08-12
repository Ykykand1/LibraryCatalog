using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;

namespace LibraryCatalog.Validation;

public class MaxCurrentYearAttribute : ValidationAttribute
{
   protected override ValidationResult? IsValid(object? value, ValidationContext context)
   {
      if(value is null) return ValidationResult.Success;
      
      var year = (int) (value);
      var yearNow = DateTime.UtcNow.Year;
      if (year > yearNow)
         
         return new ValidationResult("Error viti i prodhimit nuk mund te jete me i madhe se viti aktual");
      
      return ValidationResult.Success;
   }    
}