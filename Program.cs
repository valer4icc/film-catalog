using FilmCatalogApi.Data;
using FilmCatalogApi.Repositories;
using FilmCatalogApi.Repositories.Interfaces;
using FilmCatalogApi.Services;
using FilmCatalogApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IMovieService, MovieService>();

WebApplication app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

using (IServiceScope scope = app.Services.CreateScope())
{
    IServiceProvider serviceProvider = scope.ServiceProvider;
    AppDbContext context = serviceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(context);
}

app.Run();


// http://localhost:5140/api/movies/1
// http://localhost:5140/api/movies/by-genre/Sci-Fi
// http://localhost:5140/api/movies/by-genre/Action
// http://localhost:5140/api/movies/top/3
// http://localhost:5140/api/movies/year/2010