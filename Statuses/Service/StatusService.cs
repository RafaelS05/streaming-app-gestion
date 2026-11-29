using streaming_app_Gestion.Statuses.DTO;
using streaming_app_Gestion.Statuses.Model;
using streaming_app_Gestion.Statuses.Repository;

namespace streaming_app_Gestion.Statuses.Service
{
    public class StatusService : IStatusService
    {
        private readonly IStatusRepository _statusRepository;
        private readonly AppDbContext _context; // Unit of Work: el commit vive aquí, no en el repositorio.

        public StatusService(IStatusRepository statusRepository, AppDbContext context)
        {
            _statusRepository = statusRepository;
            _context = context;
        }

        public async Task<List<StatusResponseDto>> GetAllStatusesAsync(CancellationToken ct = default)
        {
            var items = await _statusRepository.GetAllStatusesAsync(ct);
            return items.Select(ToResponse).ToList();
        }

        public async Task<StatusResponseDto?> GetStatusByIdAsync(int id, CancellationToken ct = default)
        {
            var item = await _statusRepository.GetStatusByIdAsync(id, ct);
            return item is null ? null : ToResponse(item);
        }

        public async Task<StatusResponseDto> CreateStatusAsync(StatusCreateDto statusCreateDto, CancellationToken ct = default)
        {
            var status = new Status
            {
                statusName = statusCreateDto.Name
            };

            await _statusRepository.AddStatusAsync(status, ct);
            await _context.SaveChangesAsync(ct);

            return ToResponse(status);
        }

        public async Task<StatusResponseDto?> UpdateStatusAsync(int id, StatusUpdateDto statusUpdateDto, CancellationToken ct = default)
        {
            var status = await _statusRepository.GetStatusByIdAsync(id, ct);
            if (status is null)
            {
                return null;
            }

            status.statusName = statusUpdateDto.Name;

            _statusRepository.UpdateStatus(status);
            await _context.SaveChangesAsync(ct);

            return ToResponse(status);
        }

        public async Task<bool> DeleteStatusAsync(int id, CancellationToken ct = default)
        {
            var status = await _statusRepository.GetStatusByIdAsync(id, ct);
            if (status is null)
            {
                return false;
            }

            _statusRepository.DeleteStatus(status);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        private static StatusResponseDto ToResponse(Status status)
        {
            return new StatusResponseDto
            {
                StatusId = status.statusId,
                Name = status.statusName
            };
        }
    }
}
