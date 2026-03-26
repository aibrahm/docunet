using EcsFileNet.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Data;

/// <summary>
/// Entity Framework Core database context for the ECS FileNet document management system.
/// Inherits IdentityDbContext to provide ASP.NET Identity tables (AspNetUsers, AspNetRoles, etc.).
/// SQLite-only with WAL mode.
/// Note: Uses EnsureCreated() — delete existing ecsfilenet.db for clean schema after adding Identity.
/// </summary>
public class EcsFileNetDbContext : IdentityDbContext<ApplicationUser>
{
    public EcsFileNetDbContext(DbContextOptions<EcsFileNetDbContext> options)
        : base(options)
    {
    }

    // Core entities
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<SourceEntity> SourceEntities => Set<SourceEntity>();
    public DbSet<DocumentVersion> DocumentVersions => Set<DocumentVersion>();

    // Topics & tagging
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<DocumentTopicTag> DocumentTopicTags => Set<DocumentTopicTag>();
    public DbSet<TopicLink> TopicLinks => Set<TopicLink>();

    // Cross-references
    public DbSet<DocumentReference> DocumentReferences => Set<DocumentReference>();

    // Timeline & notifications
    public DbSet<TimelineEntry> TimelineEntries => Set<TimelineEntry>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Category ──────────────────────────────────────────────────
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(e => e.Name)
                .IsUnique();

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);
        });

        // ── SourceEntity ──────────────────────────────────────────────
        modelBuilder.Entity<SourceEntity>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(e => e.Name);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);
        });

        // ── Document ──────────────────────────────────────────────────
        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ReferenceNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(e => e.ReferenceNumber)
                .IsUnique();

            entity.Property(e => e.Barcode)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(e => e.Barcode)
                .IsUnique();

            entity.HasIndex(e => e.SequenceNumber);

            entity.Property(e => e.Subject)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.SenderName)
                .HasMaxLength(300);

            entity.Property(e => e.PreparedByDepartment)
                .HasMaxLength(200);

            entity.Property(e => e.RecipientPersonName)
                .HasMaxLength(200);

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.ActionTaken)
                .HasMaxLength(500);

            entity.Property(e => e.ActionTakenBy)
                .HasMaxLength(100);

            entity.Property(e => e.DeliveredTo)
                .HasMaxLength(200);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("datetime('now')");

            // Indexes for filtering
            entity.HasIndex(e => e.Direction);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.Urgency);
            entity.HasIndex(e => e.Deadline);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.SourceEntityId);
            entity.HasIndex(e => e.PrimaryTopicId);

            // Category FK — Restrict delete
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Documents)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // SourceEntity FK — SetNull on delete
            entity.HasOne(e => e.SourceEntity)
                .WithMany()
                .HasForeignKey(e => e.SourceEntityId)
                .OnDelete(DeleteBehavior.SetNull);

            // RecipientOrg FK — SetNull on delete (second FK to SourceEntity)
            entity.HasOne(e => e.RecipientOrg)
                .WithMany()
                .HasForeignKey(e => e.RecipientOrgId)
                .OnDelete(DeleteBehavior.SetNull);

            // Self-referencing ResponseTo — Restrict delete
            entity.HasOne(e => e.ResponseTo)
                .WithMany(d => d.Responses)
                .HasForeignKey(e => e.ResponseToId)
                .OnDelete(DeleteBehavior.Restrict);

            // PrimaryTopic FK — SetNull on delete
            entity.HasOne(e => e.PrimaryTopic)
                .WithMany()
                .HasForeignKey(e => e.PrimaryTopicId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ── DocumentVersion ───────────────────────────────────────────
        modelBuilder.Entity<DocumentVersion>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FilePath)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("datetime('now')");

            entity.HasIndex(e => e.DocumentId);

            entity.HasOne(e => e.Document)
                .WithMany(d => d.Versions)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Topic ─────────────────────────────────────────────────────
        modelBuilder.Entity<Topic>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(e => e.Name);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("datetime('now')");
        });

        // ── DocumentTopicTag (composite PK) ───────────────────────────
        modelBuilder.Entity<DocumentTopicTag>(entity =>
        {
            entity.HasKey(e => new { e.DocumentId, e.TopicId });

            entity.HasOne(e => e.Document)
                .WithMany(d => d.TopicTags)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Topic)
                .WithMany(t => t.DocumentTags)
                .HasForeignKey(e => e.TopicId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ── TopicLink (composite PK) ─────────────────────────────────
        modelBuilder.Entity<TopicLink>(entity =>
        {
            entity.HasKey(e => new { e.TopicId, e.LinkedTopicId });

            entity.HasOne(e => e.Topic)
                .WithMany(t => t.LinkedTopics)
                .HasForeignKey(e => e.TopicId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.LinkedTopic)
                .WithMany()
                .HasForeignKey(e => e.LinkedTopicId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ── DocumentReference ────────────────────────────────────────
        modelBuilder.Entity<DocumentReference>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.SourceDocumentId, e.TargetDocumentId })
                .IsUnique();

            entity.HasOne(e => e.SourceDocument)
                .WithMany(d => d.OutgoingReferences)
                .HasForeignKey(e => e.SourceDocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.TargetDocument)
                .WithMany(d => d.IncomingReferences)
                .HasForeignKey(e => e.TargetDocumentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ── TimelineEntry ────────────────────────────────────────────
        modelBuilder.Entity<TimelineEntry>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.DocumentId);
            entity.HasIndex(e => e.CreatedAt);

            entity.Property(e => e.Content)
                .HasMaxLength(4000);

            entity.Property(e => e.OldValue)
                .HasMaxLength(500);

            entity.Property(e => e.NewValue)
                .HasMaxLength(500);

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("datetime('now')");

            entity.HasOne(e => e.Document)
                .WithMany(d => d.TimelineEntries)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Notification ─────────────────────────────────────────────
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.UserId, e.IsRead });
            entity.HasIndex(e => e.DocumentId);

            entity.Property(e => e.UserId)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("datetime('now')");

            entity.HasOne(e => e.Document)
                .WithMany(d => d.Notifications)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
