using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LibraryCatalog.Models;

namespace LibraryCatalog.Data;

public static class SeedData
{
   public static async Task InitializeAsync(IServiceProvider serviceProvider)
   {
      var context = serviceProvider.GetRequiredService<LibraryCatalogContext>();
      var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
      var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

      await SeedRolesAsync(roleManager);
      await SeedAdminUserAsync(userManager);
      await SeedGuestUserAsync(userManager);
      await SeedAuthorsAndBooksAsync(context);
   }

   private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
   {
      //rolet e perdoruesve
      string[] roles = { "Admin", "Guest" };
      foreach (var role in roles)
      {
         if (!await roleManager.RoleExistsAsync(role))
         {
            await roleManager.CreateAsync(new IdentityRole(role));
         }
      }
   }

   private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
   {
      const string adminEmail = "admin@librarycatalog.local";
      const string adminPassword = "Admin123!";
      
      var adminUser = await userManager.FindByEmailAsync(adminEmail);

      if (adminUser is null)
      {
         adminUser = new ApplicationUser
         {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
         };
         
         var result = await userManager.CreateAsync(adminUser, adminPassword);
         if (result.Succeeded)
         {
            await  userManager.AddToRoleAsync(adminUser, "Admin");
         }
      }
   }

   private static async Task SeedGuestUserAsync(UserManager<ApplicationUser> userManager)
   {
      const string guestEmail = "guest@librarycatalog.local";
      const string guestPassword = "Guest123!";
      
      var guestUser = await userManager.FindByEmailAsync(guestEmail);

      if (guestUser is null)
      {
         guestUser = new ApplicationUser
         {
            UserName = guestEmail,
            Email = guestEmail,
            EmailConfirmed = true
         };
         
         var result = await userManager.CreateAsync(guestUser, guestPassword);
         if (result.Succeeded)
         {
            await userManager.AddToRoleAsync(guestUser, "Guest");
         }
      }
   }
   
   private static async Task SeedAuthorsAndBooksAsync(LibraryCatalogContext context)
   {
      if (await context.Authors.AnyAsync())
      {
         return; // te dhenat ekzistojne tashme, mos i dubliko
      }

      var tolkien = new Author { Name = "J.R.R. Tolkien" };
      var orwell = new Author { Name = "George Orwell" };

      context.Authors.AddRange(tolkien, orwell);
      await context.SaveChangesAsync();

      context.Books.AddRange(
         new Book
         {
            Title = "The Hobbit",
            Isbn = "978-0547928227",
            PublishedYear = 1937,
            Genre = "Fantasy",
            AuthorId = tolkien.Id
         },
         new Book
         {
            Title = "The Lord of the Rings",
            Isbn = "978-0618640157",
            PublishedYear = 1954,
            Genre = "Fantasy",
            AuthorId = tolkien.Id
         },
         new Book
         {
            Title = "1984",
            Isbn = "978-0451524935",
            PublishedYear = 1949,
            Genre = "Dystopian",
            AuthorId = orwell.Id
         }
      );

      await context.SaveChangesAsync();
   }
}