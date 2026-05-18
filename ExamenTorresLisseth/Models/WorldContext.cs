using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExamenTorresLisseth.Models
{
    public class WorldContext : IdentityDbContext<ApplicationUser>
    {
        public WorldContext(DbContextOptions<WorldContext> options) : base(options)
        {
        }

        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<CountryLanguage> CountryLanguages { get; set; }  

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>().ToTable("Country");
            modelBuilder.Entity<City>().ToTable("City");
            modelBuilder.Entity<CountryLanguage>().ToTable("CountryLanguage");

            modelBuilder.Entity<CountryLanguage>()
                .HasKey(cl => new { cl.CountryCode, cl.Language });
        }
    }
}