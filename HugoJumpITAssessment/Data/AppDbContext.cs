using HugoJumpITAssessment.DbModels.Tables;
using Microsoft.EntityFrameworkCore;

namespace HugoJumpITAssessment.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Product { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasKey(p => p.Id);
    }
}