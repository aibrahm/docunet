using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcsFileNet.Desktop.Data.Migrations
{
    /// <summary>
    /// Creates SQL Server Full-Text Search catalog and index for document content search.
    /// Supports Arabic (LCID 1025) and English text with automatic change tracking.
    /// </summary>
    public partial class AddFullTextSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create full-text catalog if not exists
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT * FROM sys.fulltext_catalogs WHERE name = 'DocumentCatalog')
    CREATE FULLTEXT CATALOG DocumentCatalog AS DEFAULT;
");

            // Create full-text index on Documents table
            // Use Arabic (1025) as primary language for Content and Subject columns
            // AUTO change tracking keeps the index current as documents are updated
            migrationBuilder.Sql(@"
IF NOT EXISTS (
    SELECT * FROM sys.fulltext_indexes
    WHERE object_id = OBJECT_ID('Documents')
)
BEGIN
    CREATE FULLTEXT INDEX ON Documents(Content LANGUAGE 1025, Subject LANGUAGE 1025)
    KEY INDEX PK_Documents
    ON DocumentCatalog
    WITH (CHANGE_TRACKING = AUTO);
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop full-text index first
            migrationBuilder.Sql(@"
IF EXISTS (
    SELECT * FROM sys.fulltext_indexes
    WHERE object_id = OBJECT_ID('Documents')
)
    DROP FULLTEXT INDEX ON Documents;
");

            // Drop full-text catalog
            migrationBuilder.Sql(@"
IF EXISTS (SELECT * FROM sys.fulltext_catalogs WHERE name = 'DocumentCatalog')
    DROP FULLTEXT CATALOG DocumentCatalog;
");
        }
    }
}
