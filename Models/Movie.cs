using System.ComponentModel.DataAnnotations;

namespace MiniNetflix.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public string Genre { get; set; }

        public string ImageUrl { get; set; }

        public string TrailerUrl { get; set; }
        public double Rating { get; set; }        // ex: 8.5
        public int ReleaseYear { get; set; }      // ex: 2023
        public int Duration { get; set; }
    }
}
