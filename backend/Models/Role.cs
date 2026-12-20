namespace backend.Models
{
    public class Role
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public ICollection<AppUser> Users { get; set; }
            = new List<AppUser>();
    }
}