using System;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.DAL;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
    {
        
    }

    public DbSet<Models.Product> Products { get; set; }

    public DbSet<Models.Customer> Customers { get; set; }

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Models.Customer>()
        .Property(c => c.IsACCustomer)
        .HasConversion<int>();

    modelBuilder.Entity<Models.Customer>()
        .Property(c => c.IsOliveOilCustomer)
        .HasConversion<int>();
}
}
