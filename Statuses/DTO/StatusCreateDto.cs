using System.ComponentModel.DataAnnotations;

namespace streaming_app_Gestion.Statuses.DTO
{
    public class StatusCreateDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
