
using backend.Dtos;
using backend.Models;

namespace backend.Services
{
    public class DowntimeRequestService
    {
        private readonly List<DowntimeRequest> _requests = new();
        private int _nextId = 1;

        public List<DowntimeRequest> GetAll()
        {
            return _requests;
        }

        public DowntimeRequest? GetById(int id)
        {
            return _requests.FirstOrDefault(r => r.Id == id);
        }

        public DowntimeRequest Create(CreateDowntimeRequest request)
        {
            var newRequest = new DowntimeRequest
            {
                Id = _nextId,
                Number = $"З-{_nextId:D4}",
                Title = request.Title,
                PumpId = request.PumpId,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                Status = "New",
                AssigneeId = null
            };

            _requests.Add(newRequest);
            _nextId++;

            return newRequest;
        }

        public DowntimeRequest? Assign(int id, int assigneeUserId)
        {
            var request = GetById(id);

            if (request == null)
                return null;

            request.AssigneeId = assigneeUserId;

            return request;
        }

        public DowntimeRequest? UpdateStatus(
            int id,
            string status,
            out string? error)
        {
            error = null;

            var request = GetById(id);

            if (request == null)
                return null;

            string[] allowedStatuses =
            {
                "New",
                "InProgress",
                "Closed",
                "Cancelled"
            };

            if (!allowedStatuses.Contains(status))
            {
                error = "InvalidStatus";
                return request;
            }

            if (status == "InProgress" && request.AssigneeId == null)
            {
                error = "Conflict";
                return request;
            }

            request.Status = status;

            return request;
        }
    }
}
