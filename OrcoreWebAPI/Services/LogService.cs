using OrcoreWebAPI.Context;
using OrcoreWebAPI.Models;
using OrcoreWebAPI.Events.Models;
using OrcoreWebAPI.Entities;

namespace OrcoreWebAPI.Services
{
    public class LogService
    {
        private readonly AppDBContext _dbContext;
        public LogService(AppDBContext appDBContext) 
        {
            _dbContext = appDBContext;
        }

        public void SetConnectLog(ConnectLogEvent logItem)
        {
            ConnectLog connectLog = new ConnectLog
            {
                UserId = logItem.UserId,
                Action = logItem.Action,
                IPAddress = logItem.IPAddress,
                Timestamp = logItem.Timestamp,
                Details = logItem.Details
            };
            _dbContext.connectLogs.Add(connectLog);
            _dbContext.SaveChanges();
        }
    }
}
