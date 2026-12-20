using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class DowntimeRequestService
    {
        private readonly AppDbContext _context;

        public DowntimeRequestService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DowntimeRequest>> GetAllAsync()
        {
            return await _context.DowntimeRequests
                .Include(r => r.Status)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<DowntimeRequest?> GetByIdAsync(int id)
        {
            return await _context.DowntimeRequests
                .Include(r => r.Status)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<DowntimeRequest> CreateAsync(
            CreateDowntimeRequest request,
            int createdByUserId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var newStatus = await _context.Statuses
                .SingleAsync(s => s.Code == "New");

            var newRequest = new DowntimeRequest
            {
                Number = $"TMP-{Guid.NewGuid():N}"[..16],
                Title = request.Title,
                PumpId = request.PumpId,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                StatusId = newStatus.Id,
                Status = newStatus,
                CreatedByUserId = createdByUserId,
                AssigneeUserId = null
            };

            _context.DowntimeRequests.Add(newRequest);
            await _context.SaveChangesAsync();

            newRequest.Number = $"З-{newRequest.Id:D4}";

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return newRequest;
        }

        public async Task<DowntimeRequest?> AssignAsync(
            int id,
            int assigneeUserId)
        {
            var request = await GetByIdAsync(id);

            if (request == null)
                return null;

            request.AssigneeUserId = assigneeUserId;

            await _context.SaveChangesAsync();

            return request;
        }

        public async Task<(DowntimeRequest? Request, string? Error)>
            UpdateStatusAsync(int id, string status)
        {
            var request = await GetByIdAsync(id);

            if (request == null)
                return (null, null);

            string[] allowedStatuses =
            {
                "New",
                "InProgress",
                "Closed",
                "Cancelled"
            };

            if (!allowedStatuses.Contains(status))
                return (request, "InvalidStatus");

            if (status == "InProgress" &&
                request.AssigneeUserId == null)
            {
                return (request, "Conflict");
            }

            var targetStatus = await _context.Statuses
                .SingleOrDefaultAsync(s => s.Code == status);

            if (targetStatus == null)
                return (request, "InvalidStatus");

            request.StatusId = targetStatus.Id;
            request.Status = targetStatus;

            await _context.SaveChangesAsync();

            return (request, null);
        }
    }
}