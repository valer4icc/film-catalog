using System.Collections.Generic;

namespace FilmCatalogApi.Models
{
    public class Director
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public List<Movie> Movies { get; set; } = new List<Movie>();
    }
}