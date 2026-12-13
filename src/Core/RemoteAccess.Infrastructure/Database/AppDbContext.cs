using Microsoft.EntityFrameworkCore;
using MassTransit;
using RemoteAccess.Domain.Models.Devices;
using RemoteAccess.Domain.Models.Users;

namespace RemoteAccess.Infrastructure.Database;

/// <summary>
/// Контекст базы данных
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Device> Devices => Set<Device>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PasswordSalt).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired(false);
            entity.Property(e => e.IsEmailConfirmed).IsRequired().IsConcurrencyToken();

            entity.HasIndex(e => e.Email).IsUnique();
            entity.Metadata
                .FindNavigation(nameof(User.Devices))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .HasConversion(
                    id => id.Value,
                    value => new DeviceId(value))
                .ValueGeneratedNever();
            entity.Ignore(e => e.OwnerId);
            entity.Property<Guid>("_ownerId").HasColumnName("OwnerId").IsRequired();

            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PlatformType).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.StatusVersion).IsConcurrencyToken();
            entity.Property(e => e.AgentKeyHash).HasMaxLength(32);
            entity.Property(e => e.AgentVersion);
            entity.Ignore(e => e.IsAgentEnabled);
            entity.HasIndex("_ownerId", nameof(Device.RegistrationId)).IsUnique()
                .HasDatabaseName("IX_Devices_OwnerId_RegistrationId").HasFilter("\"RegistrationId\" IS NOT NULL");
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired(false);

            entity.HasIndex("_ownerId");
            entity.HasIndex(e => e.Status);
            

            entity.HasOne<User>()
                .WithMany(u => u.Devices)
                .HasForeignKey("_ownerId")
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
