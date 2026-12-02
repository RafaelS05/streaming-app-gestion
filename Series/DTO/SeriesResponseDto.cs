namespace streaming_app_Gestion.Series.DTO
{
    public class SeriesResponseDto
    {
        public int IdSerie { get; set; }
        public string SerieName { get; set; } = string.Empty;
        public string SerieDescription { get; set; } = string.Empty;
        public DateOnly SerieReleaseDate { get; set; }

        public int ImageId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }
}
