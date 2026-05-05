namespace FilmCatalogApi.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int Year { get; set; }

        public double Rating { get; set; }

        public int GenreId { get; set; }
        public Genre? Genre { get; set; }

        public int DirectorId { get; set; }
        public Director? Director { get; set; }
    }
}