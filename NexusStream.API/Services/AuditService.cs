using NexusStream.API.Data;
using NexusStream.API.Models;

namespace NexusStream.API.Services
{
    public class AuditService
    {
        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(int? userId, string action, string entity, int? entityId, string details, string? ipAddress)
        {
            var log = new AuditLog
            {
                UserID = userId,
                Action = action,
                Entity = entity,
                EntityID = entityId,
                Details = details,
                IPAddress = ipAddress ?? "Unknown",
                Timestamp = DateTime.Now
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}