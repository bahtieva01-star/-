
namespace backend.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int RoleId { get; set; }

        public Role Role { get; set; } = null!;

        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public ICollection<DowntimeRequest> CreatedRequests { get; set; }
            = new List<DowntimeRequest>();

        public ICollection<DowntimeRequest> AssignedRequests { get; set; }
            = new List<DowntimeRequest>();
    }
}
