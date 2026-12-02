using streaming_app_Gestion.Categories.Model;
using streaming_app_Gestion.Images.Model;
using streaming_app_Gestion.Statuses.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace streaming_app_Gestion.Movies.Model
{
    public class Movie
    {
        [Key]
        public int movieId { get; set; }
        [Required]
        [MaxLength(150)]
        public string movieName { get; set; } = string.Empty;
        [Required]
        [MaxLength(1000)]
        //Max Lenght permite sobre las tablas setear una maximo de caracteres que puede tener un campo,
        //en este caso el campo movieDescription no puede superar los 1000 caracteres.
        public string movieDescription { get; set; } = string.Empty;
        public DateOnly movieReleaseDate { get; set; }
        [Required]
        public int imageId { get; set; }
        [Required]
        public int categoryId { get; set; }
        [Required]
        public int statusId { get; set; }

        [ForeignKey(nameof(imageId))]
        public Image Image { get; set; } = null!;

        [ForeignKey(nameof(categoryId))]
        public Category Category { get; set; } = null!;

        [ForeignKey(nameof(statusId))]
        public Status Status { get; set; } = null!;

    }
}
