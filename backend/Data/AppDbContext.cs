using Microsoft.EntityFrameworkCore;

namespace GectorSale.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();
    public DbSet<InvoiceEntity> Invoices => Set<InvoiceEntity>();
    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>();
    public DbSet<AuditEntryEntity> AuditEntries => Set<AuditEntryEntity>();
    public DbSet<IdempotencyRecordEntity> IdempotencyRecords => Set<IdempotencyRecordEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderEntity>(entity =>
        {
            entity.ToTable("orders");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PublicId).HasMaxLength(120).IsRequired();
            entity.HasIndex(e => e.PublicId).IsUnique();
            entity.Property(e => e.AccessToken).HasMaxLength(200).IsRequired();
            entity.Property(e => e.OrderNumber).HasMaxLength(40).IsRequired();
            entity.Property(e => e.Step).HasMaxLength(30).IsRequired();
            entity.Property(e => e.PaymentStatus).HasMaxLength(30).IsRequired();
            entity.Property(e => e.PayerName).HasMaxLength(300).IsRequired();
            entity.Property(e => e.PayerInn).HasMaxLength(40).IsRequired();
            entity.Property(e => e.PayerKpp).HasMaxLength(40).IsRequired();
            entity.Property(e => e.PayerAddress).HasMaxLength(500).IsRequired();
            entity.Property(e => e.PayerEmail).HasMaxLength(200).IsRequired();
            entity.Property(e => e.PayerNote).HasMaxLength(500).IsRequired();

            entity.HasMany(e => e.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Invoices)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Payments)
                .WithOne(p => p.Order)
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.AuditEntries)
                .WithOne(a => a.Order)
                .HasForeignKey(a => a.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItemEntity>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.OrderId, e.LineNo }).IsUnique();
            entity.Property(e => e.ClientName).HasMaxLength(500).IsRequired();
            entity.Property(e => e.SupplierName).HasMaxLength(500);
            entity.Property(e => e.SupplierSku).HasMaxLength(100);
            entity.Property(e => e.Unit).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ShippingEta).HasMaxLength(200);
        });

        modelBuilder.Entity<InvoiceEntity>(entity =>
        {
            entity.ToTable("invoices");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.OrderId, e.Version }).IsUnique();
            entity.Property(e => e.Number).HasMaxLength(60).IsRequired();
            entity.Property(e => e.Scope).HasMaxLength(20).IsRequired();
            entity.Property(e => e.SnapshotJson).HasColumnType("jsonb").IsRequired();
        });

        modelBuilder.Entity<PaymentEntity>(entity =>
        {
            entity.ToTable("payments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Provider).HasMaxLength(40).IsRequired();
            entity.Property(e => e.ExternalId).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<AuditEntryEntity>(entity =>
        {
            entity.ToTable("audit_entries");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Actor).HasMaxLength(40).IsRequired();
            entity.Property(e => e.Action).HasMaxLength(80).IsRequired();
            entity.Property(e => e.DetailsJson).HasColumnType("jsonb").IsRequired();
        });

        modelBuilder.Entity<IdempotencyRecordEntity>(entity =>
        {
            entity.ToTable("idempotency_records");
            entity.HasKey(e => e.Key);
            entity.Property(e => e.Key).HasMaxLength(200);
            entity.Property(e => e.OrderPublicId).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Action).HasMaxLength(60).IsRequired();
            entity.Property(e => e.ResponseJson).IsRequired();
        });
    }
}
