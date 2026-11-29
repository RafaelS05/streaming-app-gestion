using streaming_app_Gestion.Statuses.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace streaming_app_Gestion.Categories.Model
{
    public class Category
    {
        public int categoryId { get; set; }
        public string nameCategory { get; set; } = string.Empty;
        public string descriptionCategory { get; set; } = string.Empty;
        //FK para estados, esto debe declararse en el DTO de creación y actualización de categorías
        public int statusId { get; set; }

        // Relación con la entidad Status
        [ForeignKey(nameof(statusId))]
        public Status Status { get; set; } = null!;

    }
}
