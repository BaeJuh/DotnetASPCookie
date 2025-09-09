namespace OrcoreWebAPI.Models
{
    public class LoginRequest
    {
        public required string id { get; set; }
        public required string pw { get; set; }
        public required string lang { get; set; }
    }
}
