using EcsFileNet.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Desktop.Data;

/// <summary>
/// Entity Framework Core database context for the ECS FileNet document management system.
/// </summary>
public class EcsFileNetDbContext : DbContext
{
    public EcsFileNetDbContext(DbContextOptions<EcsFileNetDbContext> options)
        : base(options)
    {
    }

    // DbSets for domain models
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentVersion> DocumentVersions => Set<DocumentVersion>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Category entity
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.NameEn)
                .HasMaxLength(200);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Configure Document entity
        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ReferenceNumber)
                .IsRequired()
                .HasMaxLength(50);

            // Unique index on ReferenceNumber
            entity.HasIndex(e => e.ReferenceNumber)
                .IsUnique();

            entity.Property(e => e.Subject)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Content)
                .HasColumnType("nvarchar(max)");

            entity.Property(e => e.Sender)
                .HasMaxLength(300);

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            // Index on CategoryId for efficient filtering
            entity.HasIndex(e => e.CategoryId);

            // Index on ParentDocumentId for reply chain queries
            entity.HasIndex(e => e.ParentDocumentId);

            // Category relationship - Restrict delete (don't delete category if documents exist)
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Documents)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Self-referencing relationship for reply chains
            entity.HasOne(e => e.ParentDocument)
                .WithMany(d => d.ChildDocuments)
                .HasForeignKey(e => e.ParentDocumentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure DocumentVersion entity
        modelBuilder.Entity<DocumentVersion>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FilePath)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(e => e.MimeType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.OriginalFileName)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            // Index on DocumentId for version history queries
            entity.HasIndex(e => e.DocumentId);

            // Cascade delete versions when document is deleted
            entity.HasOne(e => e.Document)
                .WithMany(d => d.Versions)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Attachment entity
        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FilePath)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(e => e.MimeType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.OriginalFileName)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            // Index on DocumentId for attachment queries
            entity.HasIndex(e => e.DocumentId);

            // Cascade delete attachments when document is deleted
            entity.HasOne(e => e.Document)
                .WithMany(d => d.Attachments)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
