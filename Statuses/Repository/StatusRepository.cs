using Microsoft.EntityFrameworkCore;
using streaming_app_Gestion.Statuses.Model;

namespace streaming_app_Gestion.Statuses.Repository
{
    public class StatusRepository : IStatusRepository
    {
        private readonly AppDbContext _context;

        public StatusRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Status>> GetAllStatusesAsync(CancellationToken ct = default)
        {
            return await _context.Statuses
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Status?> GetStatusByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.statusId == id, ct);
        }

        public async Task AddStatusAsync(Status status, CancellationToken ct = default)
        {
            await _context.Statuses.AddAsync(status, ct);
        }

        // Update/Remove solo marcan la entidad en el DbContext (no hay I/O), por eso son síncronos.
        // El SaveChangesAsync lo hace el servicio (Unit of Work).
        public void UpdateStatus(Status status)
        {
            _context.Statuses.Update(status);
        }

        public void DeleteStatus(Status status)
        {
            _context.Statuses.Remove(status);
        }
    }
}
