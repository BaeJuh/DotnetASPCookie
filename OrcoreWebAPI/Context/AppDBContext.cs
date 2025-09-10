using Microsoft.EntityFrameworkCore;
using OrcoreWebAPI.Entities;

namespace OrcoreWebAPI.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<ConnectLog> connectLogs { get; set; }
    }
}
