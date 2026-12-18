
namespace backend.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string? Username { get; set; }

        public string? PasswordHash { get; set; }

        public ICollection<DowntimeRequest> CreatedRequests { get; set; }
            = new List<DowntimeRequest>();

        public ICollection<DowntimeRequest> AssignedRequests { get; set; }
            = new List<DowntimeRequest>();
    }
}
