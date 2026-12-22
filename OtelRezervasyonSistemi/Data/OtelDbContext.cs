
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonSistemi.Models;

namespace OtelRezervasyonSistemi.Data
{
    public class OtelDbContext : DbContext
    {
        public OtelDbContext(DbContextOptions<OtelDbContext> options)
            : base(options)
        {
        }

        public DbSet<Oda> Odalar { get; set; }

        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }
    }
}