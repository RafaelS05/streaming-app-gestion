using streaming_app_Gestion.Statuses.Model;

namespace streaming_app_Gestion.Statuses.Repository
{
    public interface IStatusRepository
    {
        Task<List<Status>> GetAllStatusesAsync(CancellationToken ct = default);
        Task<Status?> GetStatusByIdAsync(int id, CancellationToken ct = default);
        Task AddStatusAsync(Status status, CancellationToken ct = default);
        void UpdateStatus(Status status);
        void DeleteStatus(Status status);
    }
}
