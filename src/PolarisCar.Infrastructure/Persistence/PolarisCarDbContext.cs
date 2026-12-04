using Microsoft.EntityFrameworkCore;
using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Infrastructure.Persistence;

/// <summary>
/// Entity Framework persistence context for the CAR application.
/// </summary>
public sealed class PolarisCarDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PolarisCarDbContext"/> class.
    /// </summary>
    /// <param name="options">The configured options.</param>
    public PolarisCarDbContext(DbContextOptions<PolarisCarDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets the application users.
    /// </summary>
    public DbSet<AppUser> Users => Set<AppUser>();

    /// <summary>
    /// Gets the user roles.
    /// </summary>
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    /// <summary>
    /// Gets the active user sessions.
    /// </summary>
    public DbSet<UserSession> UserSessions => Set<UserSession>();

    /// <summary>
    /// Gets the work orders.
    /// </summary>
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

    /// <summary>
    /// Gets the work order attachments.
    /// </summary>
    public DbSet<WorkOrderAttachment> WorkOrderAttachments => Set<WorkOrderAttachment>();

    /// <summary>
    /// Gets the work order history records.
    /// </summary>
    public DbSet<WorkOrderHistory> WorkOrderHistories => Set<WorkOrderHistory>();

    /// <summary>
    /// Gets the notification outbox messages.
    /// </summary>
    public DbSet<NotificationOutboxMessage> NotificationOutboxMessages => Set<NotificationOutboxMessage>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Username).HasMaxLength(100).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasMany(x => x.Roles).WithOne(x => x.User).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasKey(x => new { x.UserId, x.Role });
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(50);
        });

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.ToTable("UserSessions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(50);
            entity.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.ToTable("WorkOrders");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Number).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.Source).HasConversion<string>().HasMaxLength(100);
            entity.Property(x => x.Severity).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Plant).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Line).HasMaxLength(100);
            entity.Property(x => x.PartNumber).HasMaxLength(100);
            entity.Property(x => x.ContainmentAction).HasMaxLength(4000);
            entity.Property(x => x.RootCause).HasMaxLength(4000);
            entity.Property(x => x.CorrectiveActionPlan).HasMaxLength(4000);
            entity.Property(x => x.VerificationNotes).HasMaxLength(4000);
            entity.Property(x => x.DeleteReason).HasMaxLength(4000);
            entity.HasIndex(x => x.Number).IsUnique();
            entity.HasMany(x => x.Attachments).WithOne().HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(x => x.History).WithOne().HasForeignKey(x => x.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkOrderAttachment>(entity =>
        {
            entity.ToTable("WorkOrderAttachments");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FileName).HasMaxLength(255).IsRequired();
            entity.Property(x => x.ContentType).HasMaxLength(255).IsRequired();
            entity.Property(x => x.StoredName).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Sha256).HasMaxLength(128).IsRequired();
        });

        modelBuilder.Entity<WorkOrderHistory>(entity =>
        {
            entity.ToTable("WorkOrderHistory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ActorRole).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Action).HasMaxLength(200).IsRequired();
            entity.Property(x => x.UserName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.FromStatus).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.ToStatus).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Field).HasMaxLength(200);
            entity.Property(x => x.OldValue).HasMaxLength(4000);
            entity.Property(x => x.NewValue).HasMaxLength(4000);
            entity.Property(x => x.Comment).HasMaxLength(4000);
        });

        modelBuilder.Entity<NotificationOutboxMessage>(entity =>
        {
            entity.ToTable("NotificationOutboxMessages");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Channel).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Recipient).HasMaxLength(320).IsRequired();
            entity.Property(x => x.DedupKey).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PayloadJson).HasColumnType("nvarchar(max)");
            entity.Property(x => x.LastError).HasMaxLength(4000);
            entity.HasIndex(x => x.DedupKey).IsUnique();
        });
    }
}
