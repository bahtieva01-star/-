
using System.ComponentModel.DataAnnotations;

namespace backend.Dtos
{
    public class UpdateDowntimeStatusRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
