using System.ComponentModel.DataAnnotations;

namespace streaming_app_Gestion.Movies.DTO
{
    public class MovieCreateDto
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

        public int CategoryId { get; set; }

        public int StatusId { get; set; }
    }
}
