using Microsoft.EntityFrameworkCore;
using PschoolAPI.Models;

namespace PschoolAPI.Data;

public class PschoolDbContext : DbContext
{
    public PschoolDbContext(DbContextOptions<PschoolDbContext> options) : base(options) { }
    
    public DbSet<Parent> Parents { get; set; }
    public DbSet<Student> Students { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Define relationship: One parent has many students
        modelBuilder.Entity<Student>()  
            .HasOne(s => s.Parent)      
            .WithMany(p => p.Students)  
            .HasForeignKey(s => s.ParentId)
            .OnDelete(DeleteBehavior.Cascade);  
        
        base.OnModelCreating(modelBuilder);  
    }
}