using System;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.DAL;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
    {
        
    }

    public DbSet<Models.Product> Products { get; set; }
    public DbSet<Models.Fault> Faults { get; set; }
    public DbSet<Models.WorkItem> WorkItems { get; set; }
    
        protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Models.WorkItem>()
            .Property(w => w.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<Models.Fault>()
            .Property(f => f.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<Models.Fault>()
            .Property(f => f.Status)
            .HasConversion<string>()
            .HasMaxLength(40);

        modelBuilder.Entity<Models.Fault>()
            .Property(f => f.IntegrationStatus)
            .HasConversion<string>()
            .HasMaxLength(20);
    }

}
