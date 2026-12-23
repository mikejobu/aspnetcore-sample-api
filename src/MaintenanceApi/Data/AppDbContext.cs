using MaintenanceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<MaintenanceTicket> Tickets => Set<MaintenanceTicket>();
    public DbSet<TicketComment> Comments => Set<TicketComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Property>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(200).IsRequired();
            e.Property(p => p.City).HasMaxLength(100);
            e.Property(p => p.State).HasMaxLength(2);
        });
        modelBuilder.Entity<Unit>(e =>
        {
            e.Property(u => u.Label).HasMaxLength(50).IsRequired();
            e.HasOne(u => u.Property).WithMany(p => p.Units)
             .HasForeignKey(u => u.PropertyId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<MaintenanceTicket>(e =>
        {
            e.Property(t => t.Title).HasMaxLength(200).IsRequired();
            e.Property(t => t.Description).HasMaxLength(4000);
            e.Property(t => t.Category).HasMaxLength(50);
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(t => new { t.Status, t.Priority });
            e.HasOne(t => t.Unit).WithMany(u => u.Tickets)
             .HasForeignKey(t => t.UnitId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<TicketComment>(e =>
        {
            e.Property(c => c.Body).HasMaxLength(2000).IsRequired();
            e.HasOne(c => c.Ticket).WithMany(t => t.Comments)
             .HasForeignKey(c => c.TicketId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
