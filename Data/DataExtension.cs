using Microsoft.EntityFrameworkCore;
namespace LibraryCatalog.Data;

public static class DataExtension
{
  public static void MigrateDatabase(this WebApplication app) 
  {
    //lejojme nje service te ekzekutohet ne runtime 
    using (var scope = app.Services.CreateScope())
    {
      var dbContext = scope.ServiceProvider.GetRequiredService<LibraryCatalogContext>();
      dbContext.Database.Migrate();
      
      SeedData.InitializeAsync(scope.ServiceProvider).GetAwaiter().GetResult();
    }
  }
}