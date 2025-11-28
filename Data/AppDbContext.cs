using Microsoft.EntityFrameworkCore;
using Mocan_Melisa_Lab4_Master.Models;

namespace Mocan_Melisa_Lab4_Master.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }
        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}
