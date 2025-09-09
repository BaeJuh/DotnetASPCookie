namespace OrcoreWebAPI.Models
{
    public class LoginResponse
    {
        public bool success { get; }
        public string clientIP { get; }

        public LoginResponse(bool success, string clientIP)
        {
            this.success = success;
            this.clientIP = clientIP;
        }
    }
}
