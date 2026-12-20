namespace backend.Models
{
    public class RequestStatus
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public ICollection<DowntimeRequest> Requests { get; set; }
            = new List<DowntimeRequest>();
    }
}