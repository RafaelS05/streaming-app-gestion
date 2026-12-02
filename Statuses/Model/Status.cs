using System.ComponentModel.DataAnnotations;

namespace streaming_app_Gestion.Statuses.Model
{
    public class Status
    {
        [Key]
        public int statusId { get; set; }
        [Required]
        [MaxLength(100)]
        public string statusName { get; set; } = string.Empty;

    }
}
