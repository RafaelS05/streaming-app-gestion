using streaming_app_Gestion.Categories.Model;
using streaming_app_Gestion.Images.Model;
using streaming_app_Gestion.Statuses.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace streaming_app_Gestion.Movies.Model
{
    public class Movie
    {
        public int movieId { get; set; }
        public string movieName { get; set; } = string.Empty;
        public string movieDescription { get; set; } = string.Empty;
        public DateOnly movieReleaseDate { get; set; }
        public int imageId { get; set; }
        public int categoryId { get; set; }
        public int statusId { get; set; }

        [ForeignKey(nameof(imageId))]
        public Image Image { get; set; } = null!;

        [ForeignKey(nameof(categoryId))]
        public Category Category { get; set; } = null!;

        [ForeignKey(nameof(statusId))]
        public Status Status { get; set; } = null!;

    }
}
