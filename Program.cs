    using LibraryCatalog.Components;
    using LibraryCatalog.Data;
    using LibraryCatalog.Repositories;
    using LibraryCatalog.Services;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;


    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.
    builder.Services.AddRazorComponents()
        .AddInteractiveServerComponents();

    var connString = builder.Configuration.GetConnectionString("LibraryCatalog");
    builder.Services.AddDbContextFactory<LibraryCatalogContext>(options =>
        options.UseSqlServer(connString));

    builder.Services.AddScoped<LibraryCatalogContext>(sp =>
        //IDbContextFactory krijon instanca te reja te DbConetext kur te kerkosh 
        sp.GetRequiredService<IDbContextFactory<LibraryCatalogContext>>().CreateDbContext());

    // builder.Services.AddSqlServer<LibraryCatalogContext>(connString);
    
    //shtojme ApplicationUser
    builder.Services.AddIdentity<ApplicationUser,IdentityRole>(options => options.SignIn.
         RequireConfirmedAccount = false)
        .AddEntityFrameworkStores<LibraryCatalogContext>()
        .AddDefaultTokenProviders();
    
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    
    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/account/login";
    });

    builder.Services.AddRazorPages();

    
    //AddScoped regjistron sherbimin qe krijohen vetem nje here per cdo request HTTP    
    //shtojme BookRepository dhe IBookRepository 
    builder.Services.AddScoped<IBookRepository , BookRepository>();
    //shtojme AuthorRepository dhe IAuthorRepository
    builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
    //shtojme FavouriteBookRepository , IFavouriteBookRepository
    builder.Services.AddScoped<IFavouriteBookRepository, FavouriteBookRepository>();

    builder.Services.AddScoped<IAuthorService  , AuthorService>();
    builder.Services.AddScoped<IBookService, BookService>();
    
    builder.Services.AddCascadingAuthenticationState();

    var app = builder.Build();
    
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }


    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
    app.UseHttpsRedirection();

    app.MapRazorPages();

    app.UseAuthentication();
    app.UseAuthorization();

  
    //therrasim databasen
    app.MigrateDatabase();

    app.UseAntiforgery();

    app.MapPost("/account/logout", async (SignInManager<ApplicationUser> signInManager) =>
    {
        await signInManager.SignOutAsync();
        return Results.Redirect("/");
    });

    app.MapStaticAssets();
    app.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode();
    
   
    app.MapControllers();

    app.Run();