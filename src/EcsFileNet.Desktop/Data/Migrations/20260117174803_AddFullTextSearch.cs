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
            // Full-Text Search setup for SQL Server
            // Note: FTS is not available in SQL Server on Linux Docker by default.
            // The SearchService has a fallback to LIKE queries when FTS is unavailable.
            //
            // To enable FTS on Windows SQL Server or Azure SQL, uncomment and run manually:
            /*
            CREATE FULLTEXT CATALOG DocumentCatalog AS DEFAULT;
            CREATE FULLTEXT INDEX ON Documents(Content LANGUAGE 1025, Subject LANGUAGE 1025)
                KEY INDEX PK_Documents
                ON DocumentCatalog
                WITH (CHANGE_TRACKING = AUTO);
            */

            // This migration is intentionally a no-op for compatibility with Linux Docker.
            // The app will use LIKE queries as fallback when FTS catalog is not present.
            migrationBuilder.Sql("SELECT 1; -- FTS setup placeholder (manual setup required on Windows/Azure)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Only attempt to drop FTS objects if they exist
            // Must run outside transaction (SQL Server limitation for FTS operations)
            migrationBuilder.Sql(@"
-- Drop full-text index if exists
IF EXISTS (
    SELECT * FROM sys.fulltext_indexes
    WHERE object_id = OBJECT_ID('Documents')
)
    DROP FULLTEXT INDEX ON Documents;

-- Drop full-text catalog if exists
IF EXISTS (SELECT * FROM sys.fulltext_catalogs WHERE name = 'DocumentCatalog')
    DROP FULLTEXT CATALOG DocumentCatalog;
", suppressTransaction: true);
        }
    }
}
