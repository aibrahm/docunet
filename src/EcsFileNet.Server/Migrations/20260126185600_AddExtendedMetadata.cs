using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcsFileNet.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddExtendedMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create SourceEntities table
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SourceEntities')
                BEGIN
                    CREATE TABLE SourceEntities (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Name NVARCHAR(200) NOT NULL,
                        NameEn NVARCHAR(200) NULL,
                        Code NVARCHAR(20) NULL,
                        IsActive BIT NOT NULL DEFAULT 1,
                        DisplayOrder INT NOT NULL DEFAULT 0,
                        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
                        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
                    );
                    CREATE UNIQUE INDEX IX_SourceEntities_Code ON SourceEntities(Code) WHERE Code IS NOT NULL;
                END
            ");

            // Add extended metadata columns to Documents table
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'DocumentType')
                    ALTER TABLE Documents ADD DocumentType INT NOT NULL DEFAULT 0;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'SubType')
                    ALTER TABLE Documents ADD SubType INT NOT NULL DEFAULT 0;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'SourceEntityId')
                    ALTER TABLE Documents ADD SourceEntityId INT NULL;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'Urgency')
                    ALTER TABLE Documents ADD Urgency INT NOT NULL DEFAULT 0;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'Confidentiality')
                    ALTER TABLE Documents ADD Confidentiality INT NOT NULL DEFAULT 0;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'ResponsiblePersonName')
                    ALTER TABLE Documents ADD ResponsiblePersonName NVARCHAR(200) NULL;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'ResponsiblePersonPhone')
                    ALTER TABLE Documents ADD ResponsiblePersonPhone NVARCHAR(50) NULL;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'ResponsiblePersonEmail')
                    ALTER TABLE Documents ADD ResponsiblePersonEmail NVARCHAR(200) NULL;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'RegistrationDate')
                    ALTER TABLE Documents ADD RegistrationDate DATETIME2 NULL;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'ExpectedCompletionDate')
                    ALTER TABLE Documents ADD ExpectedCompletionDate DATETIME2 NULL;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'ActualCompletionDate')
                    ALTER TABLE Documents ADD ActualCompletionDate DATETIME2 NULL;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'FollowUpDate')
                    ALTER TABLE Documents ADD FollowUpDate DATETIME2 NULL;

                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Documents') AND name = 'Notes')
                    ALTER TABLE Documents ADD Notes NVARCHAR(MAX) NULL;
            ");

            // Add FK constraint for SourceEntityId
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Documents_SourceEntities_SourceEntityId')
                    ALTER TABLE Documents ADD CONSTRAINT FK_Documents_SourceEntities_SourceEntityId
                    FOREIGN KEY (SourceEntityId) REFERENCES SourceEntities(Id) ON DELETE SET NULL;
            ");

            // Add indexes
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Documents_DocumentType')
                    CREATE INDEX IX_Documents_DocumentType ON Documents(DocumentType);

                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Documents_Urgency')
                    CREATE INDEX IX_Documents_Urgency ON Documents(Urgency);

                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Documents_ExpectedCompletionDate')
                    CREATE INDEX IX_Documents_ExpectedCompletionDate ON Documents(ExpectedCompletionDate);

                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Documents_SourceEntityId')
                    CREATE INDEX IX_Documents_SourceEntityId ON Documents(SourceEntityId);
            ");

            // Insert into migrations history so EF knows about existing schema
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM __EFMigrationsHistory WHERE MigrationId = '00000000000000_InitialCreate')
                    INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('00000000000000_InitialCreate', '9.0.0');
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove indexes
            migrationBuilder.Sql("DROP INDEX IF EXISTS IX_Documents_SourceEntityId ON Documents;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IX_Documents_ExpectedCompletionDate ON Documents;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IX_Documents_Urgency ON Documents;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IX_Documents_DocumentType ON Documents;");

            // Remove FK
            migrationBuilder.Sql("ALTER TABLE Documents DROP CONSTRAINT IF EXISTS FK_Documents_SourceEntities_SourceEntityId;");

            // Remove columns (reverse order)
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS Notes;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS FollowUpDate;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS ActualCompletionDate;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS ExpectedCompletionDate;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS RegistrationDate;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS ResponsiblePersonEmail;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS ResponsiblePersonPhone;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS ResponsiblePersonName;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS Confidentiality;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS Urgency;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS SourceEntityId;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS SubType;");
            migrationBuilder.Sql("ALTER TABLE Documents DROP COLUMN IF EXISTS DocumentType;");

            // Drop SourceEntities table
            migrationBuilder.Sql("DROP TABLE IF EXISTS SourceEntities;");
        }
    }
}
