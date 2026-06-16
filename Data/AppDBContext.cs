using Microsoft.EntityFrameworkCore;
using ML_2025.Models;

namespace ML_2025.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<RegraSistema> RegrasSistema { get; set; }
        public DbSet<Analise> Analises { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
    }
}