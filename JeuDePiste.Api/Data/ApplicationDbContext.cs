using JeuDePiste.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace JeuDePiste.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Aventure> Aventures { get; set; }

        public DbSet<Enigme> Enigmes { get; set; }

        public DbSet<Partie> Parties { get; set; }

        public DbSet<ProgressionEnigme> ProgressionsEnigmes { get; set; }

        public DbSet<Recompense> Recompenses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProgressionEnigme>()
                .HasOne(p => p.Enigme)
                .WithMany()
                .HasForeignKey(p => p.EnigmeId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
