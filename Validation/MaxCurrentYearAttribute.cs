using System.ComponentModel.DataAnnotations;


namespace LibraryCatalog.Validation;

public class MaxCurrentYearAttribute : ValidationAttribute
{
   protected override ValidationResult? IsValid(object? value, ValidationContext context)
   {
      //kontrollojme nqs value eshte null
      if(value is null) return ValidationResult.Success;
      
      //marrim vitin dhe e bejme casting ne int
      var year = (int) (value);
      //marrim vitin aktual
      var yearNow = DateTime.UtcNow.Year;
      //kontrollojme nqs viti i dhene eshte me i madhe se viti aktual
      if (year > yearNow)
         //nqs eshte
         return new ValidationResult("Error viti i prodhimit nuk mund te jete me i madhe se viti aktual");
      //nqs seshte
      return ValidationResult.Success;
   }    
}