using CyberNet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CyberNet.Infrastructure.Data;

public class CyberNetDbContext : DbContext
{
    public CyberNetDbContext(DbContextOptions<CyberNetDbContext> options) : base(options)
    {
    }

    public DbSet<Identity> Identities { get; set; }
    public DbSet<NeuralLink> NeuralLinks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Identity configuration
        modelBuilder.Entity<Identity>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Username)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.AvatarUrl)
                .HasMaxLength(500);

            entity.Property(e => e.Bio)
                .HasMaxLength(1000);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.Property(e => e.IsActive)
                .IsRequired();

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // NeuralLink configuration
        modelBuilder.Entity<NeuralLink>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.SenderId)
                .IsRequired();

            entity.Property(e => e.ReceiverId)
                .IsRequired();

            entity.Property(e => e.LinkType)
                .IsRequired()
                .HasConversion<int>();

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<int>();

            entity.Property(e => e.Message)
                .HasMaxLength(500);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.AcceptedAt);

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            // Relationships
            entity.HasOne(e => e.Sender)
                .WithMany(i => i.SentLinks)
                .HasForeignKey(e => e.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Receiver)
                .WithMany(i => i.ReceivedLinks)
                .HasForeignKey(e => e.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate links
            entity.HasIndex(e => new { e.SenderId, e.ReceiverId }).IsUnique();
        });
    }
}
