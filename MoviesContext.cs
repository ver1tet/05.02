using ConsoleApp25.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace ConsoleApp25
{
    public class MoviesContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Movie> Movies { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=FluentMoviesDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();   
            });

         
            modelBuilder.Entity<Movie>(entity =>
            {
                entity.Property(m => m.DateAdded)
                      .HasDefaultValueSql("GETDATE()");


                entity.ToTable(t => t.HasCheckConstraint("CK_ReleaseYear", "[ReleaseYear] > 0"));

                entity.HasOne(m => m.User)
                      .WithMany(u => u.Movies)
                      .HasForeignKey(m => m.UserId);
            });
        }
    }
}
