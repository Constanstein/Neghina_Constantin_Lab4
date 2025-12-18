using Microsoft.EntityFrameworkCore;
using Neghina_Constantin_Lab4.Models; 

namespace Neghina_Constantin_Lab4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

 
        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}