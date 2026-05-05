using FilmCatalogApi.Models;

namespace FilmCatalogApi.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Genres.Any())
            {
                List<Genre> genres = new List<Genre>
                {
                    new Genre { Name = "Action" },
                    new Genre { Name = "Drama" },
                    new Genre { Name = "Sci-Fi" }
                };

                context.Genres.AddRange(genres);
                context.SaveChanges();
            }

            if (!context.Directors.Any())
            {
                List<Director> directors = new List<Director>
                {
                    new Director { FullName = "Christopher Nolan", Country = "UK" },
                    new Director { FullName = "James Cameron", Country = "Canada" },
                    new Director { FullName = "Ridley Scott", Country = "UK" }
                };

                context.Directors.AddRange(directors);
                context.SaveChanges();
            }

            if (!context.Movies.Any())
            {
                Genre? actionGenre = context.Genres.FirstOrDefault(g => g.Name == "Action");
                Genre? dramaGenre = context.Genres.FirstOrDefault(g => g.Name == "Drama");
                Genre? sciFiGenre = context.Genres.FirstOrDefault(g => g.Name == "Sci-Fi");

                Director? nolan = context.Directors.FirstOrDefault(d => d.FullName == "Christopher Nolan");
                Director? cameron = context.Directors.FirstOrDefault(d => d.FullName == "James Cameron");
                Director? scott = context.Directors.FirstOrDefault(d => d.FullName == "Ridley Scott");

                if (actionGenre != null && dramaGenre != null && sciFiGenre != null &&
                    nolan != null && cameron != null && scott != null)
                {
                    List<Movie> movies = new List<Movie>
                    {
                        new Movie
                        {
                            Title = "Inception",
                            Year = 2010,
                            Rating = 8.8,
                            GenreId = sciFiGenre.Id,
                            DirectorId = nolan.Id
                        },
                        new Movie
                        {
                            Title = "Interstellar",
                            Year = 2014,
                            Rating = 8.7,
                            GenreId = sciFiGenre.Id,
                            DirectorId = nolan.Id
                        },
                        new Movie
                        {
                            Title = "Gladiator",
                            Year = 2000,
                            Rating = 8.5,
                            GenreId = actionGenre.Id,
                            DirectorId = scott.Id
                        },
                        new Movie
                        {
                            Title = "Titanic",
                            Year = 1997,
                            Rating = 7.9,
                            GenreId = dramaGenre.Id,
                            DirectorId = cameron.Id
                        },
                        new Movie
                        {
                            Title = "Avatar",
                            Year = 2009,
                            Rating = 7.8,
                            GenreId = sciFiGenre.Id,
                            DirectorId = cameron.Id
                        }
                    };

                    context.Movies.AddRange(movies);
                    context.SaveChanges();
                }
            }
        }
    }
}