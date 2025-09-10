using System.ComponentModel.DataAnnotations;

namespace OrcoreWebAPI.Entities
{
    public class ConnectLog
    {
        public long Id { get; set; }
        [Required]
        public string UserId { get; set; } = "";
        [Required]
        public string Action { get; set; } = "";
        [Required]
        public string IPAddress { get; set; } = "";
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public string? Details { get; set; }
    }
}
