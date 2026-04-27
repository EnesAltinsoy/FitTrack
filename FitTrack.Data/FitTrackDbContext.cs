using Microsoft.EntityFrameworkCore;

namespace FitTrack.Data
{
    public class FitTrackDbContext : DbContext
    {
        public FitTrackDbContext()
        {
            // Veritabanını ve tabloları garantiye alır
            Database.EnsureCreated();
        }

        public DbSet<Member> Members { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlite("Data Source=fittrack.db");
        }
    }
}