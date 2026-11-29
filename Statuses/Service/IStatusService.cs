using streaming_app_Gestion.Statuses.DTO;

namespace streaming_app_Gestion.Statuses.Service
{
    public interface IStatusService
    {
        Task<List<StatusResponseDto>> GetAllStatusesAsync(CancellationToken ct = default);
        Task<StatusResponseDto?> GetStatusByIdAsync(int id, CancellationToken ct = default);
        Task<StatusResponseDto> CreateStatusAsync(StatusCreateDto statusCreateDto, CancellationToken ct = default);
        Task<StatusResponseDto?> UpdateStatusAsync(int id, StatusUpdateDto statusUpdateDto, CancellationToken ct = default);
        Task<bool> DeleteStatusAsync(int id, CancellationToken ct = default);
    }
}
