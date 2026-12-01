
using Microsoft.EntityFrameworkCore;
using MotoPartsAPI.Models;

namespace MotoPartsAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Database tables
    public DbSet<User> Users => Set<User>();

    public DbSet<Piece> Pieces => Set<Piece>();

    public DbSet<InventoryMovement> InventoryMovements
        => Set<InventoryMovement>();

    public DbSet<PieceRequest> PieceRequests
        => Set<PieceRequest>();

    public DbSet<RequestDetail> RequestDetails
        => Set<RequestDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // USER
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.FullName)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(u => u.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.Property(u => u.Role)
                .HasConversion<string>();
        });

        // PIECE
        modelBuilder.Entity<Piece>(entity =>
        {
            entity.HasIndex(p => p.Code).IsUnique();

            entity.Property(p => p.Code)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(p => p.Name)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(p => p.PurchasePrice)
                .HasPrecision(12, 2);

            entity.Property(p => p.SalePrice)
                .HasPrecision(12, 2);
        });

        // INVENTORY MOVEMENT
        modelBuilder.Entity<InventoryMovement>(entity =>
        {
            entity.Property(m => m.MovementType)
                .HasConversion<string>();

            entity.HasOne(m => m.Piece)
                .WithMany(p => p.InventoryMovements)
                .HasForeignKey(m => m.PieceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.User)
                .WithMany(u => u.InventoryMovements)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PIECE REQUEST
        modelBuilder.Entity<PieceRequest>(entity =>
        {
            entity.Property(r => r.Status)
                .HasConversion<string>();

            entity.HasOne(r => r.User)
                .WithMany(u => u.PieceRequests)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // REQUEST DETAIL
        modelBuilder.Entity<RequestDetail>(entity =>
        {
            entity.HasOne(d => d.Request)
                .WithMany(r => r.Details)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Piece)
                .WithMany(p => p.RequestDetails)
                .HasForeignKey(d => d.PieceId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
