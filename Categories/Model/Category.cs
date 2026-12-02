using streaming_app_Gestion.Statuses.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace streaming_app_Gestion.Categories.Model
{
    public class Category
    {
        [Key]
        public int categoryId { get; set; }
        [Required]
        [MaxLength(100)]
        public string nameCategory { get; set; } = string.Empty;
        [MaxLength(200)]
        public string descriptionCategory { get; set; } = string.Empty;
        //FK para estados, esto debe declararse en el DTO de creación y actualización de categorías
        public int statusId { get; set; }

        // Relación con la entidad Status
        [ForeignKey(nameof(statusId))]
        public Status Status { get; set; } = null!;

    }
}
