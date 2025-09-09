using System.Security.Claims;

namespace OrcoreWebAPI.Models
{
    public class ClaimItem
    {
        public static readonly string Name = ClaimTypes.Name;
        public static readonly string Id = ClaimTypes.NameIdentifier;
        public static readonly string ClientIP = "ClientIP";
        public static readonly string Language = "Language";
    }
}
