using carservice_tracker_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace carservice_tracker_backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<ServiceLog> ServiceLogs => Set<ServiceLog>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.LineUid)
            .IsUnique();

        modelBuilder.Entity<Car>()
            .HasOne(c => c.User)
            .WithMany(u => u.Cars)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ServiceLog>()
            .HasOne(s => s.Car)
            .WithMany(c => c.ServiceLogs)
            .HasForeignKey(s => s.CarId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
