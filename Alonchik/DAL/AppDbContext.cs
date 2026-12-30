using System;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.DAL;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
    {
        
    }

    public DbSet<Models.Product> Products { get; set; }
}
