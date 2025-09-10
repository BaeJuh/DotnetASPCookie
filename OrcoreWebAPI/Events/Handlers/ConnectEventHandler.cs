using OrcoreWebAPI.Events.Models;
using OrcoreWebAPI.Services;

namespace OrcoreWebAPI.Events.Handlers
{
    public class ConnectEventHandler
    {
        //private readonly LogService _logService;
        //public ConnectEventHandler(LogService logService) { _logService = logService; }

        //public void SetLog(ConnectLogEvent logEvent) 
        //{
        //    _ = Task.Run(() => _logService.SetConnectLog(logEvent));
        //}

        private readonly IServiceScopeFactory _scopeFactory;

        public ConnectEventHandler(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public void SetLog(ConnectLogEvent logEvent)
        {
            _ = Task.Run(() =>
            {
                using var scope = _scopeFactory.CreateScope();
                var logService = scope.ServiceProvider.GetRequiredService<LogService>();
                logService.SetConnectLog(logEvent);
            });
        }
    }
}
