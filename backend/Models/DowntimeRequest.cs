namespace backend.Models
{
    public class DowntimeRequest
    {
        public int Id { get; set; }

        public string Number { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int PumpId { get; set; }

        public Pump Pump { get; set; } = null!;

        public int StatusId { get; set; }

        public RequestStatus Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public int CreatedByUserId { get; set; }

        public AppUser CreatedByUser { get; set; } = null!;

        public int? AssigneeUserId { get; set; }

        public AppUser? AssigneeUser { get; set; }
    }
}