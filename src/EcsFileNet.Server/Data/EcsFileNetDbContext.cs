using EcsFileNet.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace EcsFileNet.Server.Data;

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
    public DbSet<DocumentLink> DocumentLinks => Set<DocumentLink>();
    public DbSet<DocumentKeyword> DocumentKeywords => Set<DocumentKeyword>();
    public DbSet<SourceEntity> SourceEntities => Set<SourceEntity>();

    // Workflow DbSets
    public DbSet<WorkflowTransition> WorkflowTransitions => Set<WorkflowTransition>();
    public DbSet<WorkflowAssignment> WorkflowAssignments => Set<WorkflowAssignment>();
    public DbSet<WorkflowComment> WorkflowComments => Set<WorkflowComment>();

    // Annotation DbSet
    public DbSet<DocumentAnnotation> DocumentAnnotations => Set<DocumentAnnotation>();

    // Signature DbSet
    public DbSet<DocumentSignature> DocumentSignatures => Set<DocumentSignature>();

    // Audit DbSet
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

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

            // Document links (outgoing)
            entity.HasMany(e => e.OutgoingLinks)
                .WithOne(l => l.SourceDocument)
                .HasForeignKey(l => l.SourceDocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Document links (incoming)
            entity.HasMany(e => e.IncomingLinks)
                .WithOne(l => l.TargetDocument)
                .HasForeignKey(l => l.TargetDocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Document keywords
            entity.HasMany(e => e.Keywords)
                .WithOne(k => k.Document)
                .HasForeignKey(k => k.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Extended metadata fields
            entity.Property(e => e.ResponsiblePersonName)
                .HasMaxLength(200);

            entity.Property(e => e.ResponsiblePersonPhone)
                .HasMaxLength(50);

            entity.Property(e => e.ResponsiblePersonEmail)
                .HasMaxLength(200);

            entity.Property(e => e.Notes)
                .HasColumnType("nvarchar(max)");

            // Document -> SourceEntity relationship
            entity.HasOne(e => e.SourceEntity)
                .WithMany()
                .HasForeignKey(e => e.SourceEntityId)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes for extended metadata
            entity.HasIndex(e => e.DocumentType);
            entity.HasIndex(e => e.Urgency);
            entity.HasIndex(e => e.ExpectedCompletionDate);

            // Archive metadata (Phase 16)
            entity.Property(e => e.ArchivedBy)
                .HasMaxLength(256);

            entity.Property(e => e.ArchivedByDisplayName)
                .HasMaxLength(256);

            entity.Property(e => e.ArchiveReason)
                .HasMaxLength(1000);

            entity.Property(e => e.RetentionPolicyMonths)
                .HasDefaultValue(60);

            // Ignore computed property - not stored in database
            entity.Ignore(e => e.RetentionExpiryDate);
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

        // Configure DocumentLink entity
        modelBuilder.Entity<DocumentLink>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Unique index on (SourceDocumentId, TargetDocumentId) to prevent duplicate links
            entity.HasIndex(e => new { e.SourceDocumentId, e.TargetDocumentId })
                .IsUnique();

            // Index on TargetDocumentId for reverse lookups
            entity.HasIndex(e => e.TargetDocumentId);

            entity.Property(e => e.SimilarityScore);

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Configure DocumentKeyword entity
        modelBuilder.Entity<DocumentKeyword>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Identity column for Id
            entity.Property(e => e.Id)
                .UseIdentityColumn();

            // Unique index on (DocumentId, Keyword) to prevent duplicate keywords per doc
            entity.HasIndex(e => new { e.DocumentId, e.Keyword })
                .IsUnique();

            // Index on Keyword for similarity queries
            entity.HasIndex(e => e.Keyword);

            entity.Property(e => e.Keyword)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Configure SourceEntity entity
        modelBuilder.Entity<SourceEntity>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.NameEn)
                .HasMaxLength(200);

            entity.Property(e => e.Code)
                .HasMaxLength(20);

            entity.HasIndex(e => e.Code)
                .IsUnique()
                .HasFilter("[Code] IS NOT NULL");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Configure WorkflowTransition entity
        modelBuilder.Entity<WorkflowTransition>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ActorUsername)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.ActorDisplayName)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Comment)
                .HasMaxLength(2000);

            entity.HasIndex(e => e.DocumentId);
            entity.HasIndex(e => e.TransitionedAt);

            entity.HasOne(e => e.Document)
                .WithMany(d => d.WorkflowTransitions)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure WorkflowAssignment entity
        modelBuilder.Entity<WorkflowAssignment>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.AssignedToUsername)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.AssignedToDisplayName)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.AssignedByUsername)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.AssignedByDisplayName)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.AssignmentNotes)
                .HasMaxLength(1000);

            entity.HasIndex(e => e.DocumentId);
            entity.HasIndex(e => new { e.AssignedToUsername, e.IsActive });

            entity.HasOne(e => e.Document)
                .WithMany(d => d.WorkflowAssignments)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure WorkflowComment entity
        modelBuilder.Entity<WorkflowComment>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Content)
                .IsRequired()
                .HasMaxLength(4000);

            entity.Property(e => e.AuthorUsername)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.AuthorDisplayName)
                .IsRequired()
                .HasMaxLength(256);

            entity.HasIndex(e => e.DocumentId);
            entity.HasIndex(e => e.CreatedAt);

            entity.HasOne(e => e.Document)
                .WithMany(d => d.WorkflowComments)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure DocumentAnnotation entity
        modelBuilder.Entity<DocumentAnnotation>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Text)
                .HasMaxLength(4000);

            entity.Property(e => e.Color)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.CreatedBy)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.CreatedByDisplayName)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(256);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.DocumentId);
            entity.HasIndex(e => new { e.DocumentId, e.PageNumber });

            entity.HasOne(e => e.Document)
                .WithMany(d => d.Annotations)
                .HasForeignKey(e => e.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure DocumentSignature entity
        modelBuilder.Entity<DocumentSignature>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.HasOne(s => s.Document)
                .WithMany(d => d.Signatures)
                .HasForeignKey(s => s.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for efficient querying
            entity.HasIndex(s => new { s.DocumentId, s.OrderIndex });
            entity.HasIndex(s => s.AssignedToUsername);
            entity.HasIndex(s => s.Status);

            // Enum conversions
            entity.Property(s => s.RequiredRole).HasConversion<int>();
            entity.Property(s => s.Status).HasConversion<int>();

            // Column types and max lengths
            entity.Property(s => s.SignatureImage).HasColumnType("varbinary(max)");
            entity.Property(s => s.CreatedBy).HasMaxLength(100);
            entity.Property(s => s.CreatedByDisplayName).HasMaxLength(200);
            entity.Property(s => s.AssignedToUsername).HasMaxLength(100);
            entity.Property(s => s.AssignedToDisplayName).HasMaxLength(200);
            entity.Property(s => s.AssignmentNotes).HasMaxLength(1000);
            entity.Property(s => s.SignerName).HasMaxLength(200);
            entity.Property(s => s.SignerEmail).HasMaxLength(200);
            entity.Property(s => s.SignerPhone).HasMaxLength(50);
            entity.Property(s => s.SignerNotes).HasMaxLength(2000);
            entity.Property(s => s.RejectionReason).HasMaxLength(2000);
            entity.Property(s => s.UpdatedBy).HasMaxLength(100);

            entity.Property(s => s.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Configure AuditLog entity
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");

            entity.HasKey(e => e.Id);

            // Required fields
            entity.Property(e => e.Action)
                .IsRequired();

            entity.Property(e => e.EntityType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Username)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Timestamp)
                .IsRequired();

            // Optional fields with max lengths
            entity.Property(e => e.EntityDescription)
                .HasMaxLength(500);

            entity.Property(e => e.UserDisplayName)
                .HasMaxLength(256);

            entity.Property(e => e.IpAddress)
                .HasMaxLength(50);

            entity.Property(e => e.UserAgent)
                .HasMaxLength(500);

            entity.Property(e => e.AdditionalData)
                .HasMaxLength(4000);

            // Indexes for efficient querying
            // Index on (Username, Timestamp) for "my activity" queries
            entity.HasIndex(e => new { e.Username, e.Timestamp });

            // Index on (EntityType, EntityId) for "entity history" queries
            entity.HasIndex(e => new { e.EntityType, e.EntityId });

            // Index on Timestamp for chronological queries
            entity.HasIndex(e => e.Timestamp);
        });
    }
}
