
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
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<DowntimeRequest?> GetByIdAsync(int id)
        {
            return await _context.DowntimeRequests
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<DowntimeRequest> CreateAsync(
            CreateDowntimeRequest request)
        {
            var nextId = (await _context.DowntimeRequests
                .MaxAsync(r => (int?)r.Id) ?? 0) + 1;

            var newRequest = new DowntimeRequest
            {
                Number = $"З-{nextId:D4}",
                Title = request.Title,
                PumpId = request.PumpId,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                Status = "New",
                CreatedByUserId = 1,
                AssigneeUserId = null
            };

            _context.DowntimeRequests.Add(newRequest);
            await _context.SaveChangesAsync();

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

            request.Status = status;

            await _context.SaveChangesAsync();

            return (request, null);
        }
    }
}
