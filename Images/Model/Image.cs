namespace streaming_app_Gestion.Images.Model
{
    public class Image
    {
        public int imageId { get; set; }
        public IFormFile imageFile { get; set; } = null!;
        public string firebaseUrl { get; set; } = string.Empty;
        public DateTime imageDate { get; set; } = DateTime.UtcNow;
    }
}
