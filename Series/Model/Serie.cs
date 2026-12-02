using streaming_app_Gestion.Categories.Model;
using streaming_app_Gestion.Images.Model;
using streaming_app_Gestion.Statuses.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace streaming_app_Gestion.Series.Model
{
    public class Serie
    {
        public int serieId { get; set; }
        public string serieName { get; set; } = string.Empty;
        public string serieDescription { get; set; } = string.Empty;
        public DateOnly serieReleaseDate { get; set; }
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
