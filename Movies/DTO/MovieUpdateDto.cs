using System.ComponentModel.DataAnnotations;

namespace streaming_app_Gestion.Movies.DTO
{
    public class MovieUpdateDto
    {
        [Required]
        [MaxLength(150)]
        public string MovieName { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string MovieDescription { get; set; } = string.Empty;

        public DateOnly MovieReleaseDate { get; set; }

        [Required]
        public string ImageFile { get; set; } = null!;

        public int IdCategory { get; set; }

        public int IdStatues { get; set; }
    }
}
