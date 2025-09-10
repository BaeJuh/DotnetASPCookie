using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OrcoreWebAPI.Events.Models
{
    public class ConnectLogEvent
    {
        public string UserId { get; private set; }
        public string Action { get; private set; }
        public string IPAddress { get; private set; }
        public DateTime Timestamp { get; private set; }
        public string? Details { get; private set; }

        public ConnectLogEvent(Builder builder) 
        {
            this.UserId = builder.UserId;
            this.Action = builder.Action;
            this.IPAddress = builder.IPAddress;
            this.Details = builder.Details;
            this.Timestamp = DateTime.UtcNow;
        }
        public class Builder
        {
            public string UserId = "";
            public string Action = "";
            public string IPAddress = "";
            public string? Details;

            public Builder SetUserId(string userId) { UserId = userId; return this; }
            public Builder SetAction(string action) { Action = action; return this; }
            public Builder SetIPAddress(string ipAddress) { IPAddress = ipAddress; return this; }
            public Builder SetDetails(string details) { Details = details; return this; }
            public ConnectLogEvent Build() => new ConnectLogEvent(this);
        }
    }
}
