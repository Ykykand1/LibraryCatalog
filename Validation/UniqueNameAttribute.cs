using System.ComponentModel.DataAnnotations;
using LibraryCatalog.Data;
using LibraryCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryCatalog.Validation;

public class UniqueNameAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        //kontrollojme nqs value eshte null
        if (value is null)
        {
            return ValidationResult.Success;
        }
        //Dependency Injection 
        //marrim sherbimin
        var db = validationContext.GetService(
            //kasting ne IDbContextFactory , me typeof marrim tipin 
            typeof(IDbContextFactory<LibraryCatalogContext>)) as IDbContextFactory<LibraryCatalogContext>;

        //kontrollojme nqs sherbimi eshte null
        if (db is null)
        {
            return ValidationResult.Success;
        }
       
        //marrim emrin e kthejme ne String
        var name = value.ToString();

        var author = validationContext.ObjectInstance as Author;
        //kontrollojme nqs autori eshte null
        if (author is null)
        {
            return ValidationResult.Success;
        }

        using var context = db.CreateDbContext();

        //marrim cdo autore 
        var duplicate = context.Authors
                //kontrollojme nqs ka autor me te njejtin emer por id e ndryshme
            .Any(a => a.Name == name
                      && a.Id != author.Id);

        //nqs ka duplikata
        if (duplicate) return new ValidationResult("Autori ekziston tashme");
        
        //nqs ska duplikata
        return ValidationResult.Success;
    }
}