# SQL Server Full-Text Search Setup

This document describes the Full-Text Search (FTS) configuration for Arabic and English document content search.

## Requirements

### SQL Server Components

SQL Server Full-Text Search requires the Full-Text Search component to be installed:

- **SQL Server Edition**: Any edition (Express, Standard, Enterprise)
- **Component**: Full-Text and Semantic Extractions for Search

### Docker Setup

When using SQL Server in Docker, ensure you use an image that includes FTS:

```bash
# Microsoft SQL Server with Full-Text Search enabled
docker run -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=YourStrong@Password" \
  -e "MSSQL_PID=Express" \
  -p 1433:1433 \
  --name sqlserver \
  mcr.microsoft.com/mssql/server:2022-latest
```

**Note**: The standard SQL Server Docker images include Full-Text Search support.

## Migration

The FTS catalog and index are created by the `AddFullTextSearch` migration:

```bash
# Apply the migration
dotnet ef database update -p src/EcsFileNet.Desktop
```

### What the Migration Creates

1. **Full-Text Catalog**: `DocumentCatalog`
   - Default catalog for the database
   - Used to store FTS indexes

2. **Full-Text Index** on `Documents` table:
   - Indexed columns: `Content`, `Subject`
   - Language: Arabic (LCID 1025)
   - Change Tracking: AUTO (index updates automatically)

### SQL Commands (Reference)

```sql
-- Create full-text catalog
CREATE FULLTEXT CATALOG DocumentCatalog AS DEFAULT;

-- Create full-text index
CREATE FULLTEXT INDEX ON Documents(Content LANGUAGE 1025, Subject LANGUAGE 1025)
KEY INDEX PK_Documents
ON DocumentCatalog
WITH (CHANGE_TRACKING = AUTO);
```

## How It Works

### Search Query Pattern

The search uses `FREETEXT` for natural language queries:

```sql
SELECT d.*
FROM Documents d
WHERE FREETEXT((d.Content, d.Subject), @searchQuery)
ORDER BY d.ReceivedDate DESC
```

### Arabic Language Support

- **Language ID 1025**: Arabic word breaker
- Supports Arabic text segmentation
- Works with mixed Arabic/English content

### Fallback Behavior

If FTS is not available (catalog missing), the service falls back to `LIKE` queries:

```csharp
// Fallback query
.Where(d => d.Subject.Contains(query) ||
           (d.Content != null && d.Content.Contains(query)))
```

## Testing

### Verify FTS Installation

```sql
-- Check if Full-Text Search is installed
SELECT FULLTEXTSERVICEPROPERTY('IsFulltextInstalled') AS IsInstalled;

-- Check if catalog exists
SELECT * FROM sys.fulltext_catalogs WHERE name = 'DocumentCatalog';

-- Check if index exists on Documents table
SELECT * FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID('Documents');
```

### Test Search Functionality

1. Upload a document with Arabic text
2. Wait for OCR extraction (check `OcrStatus = Completed`)
3. Search for an Arabic word from the document
4. Verify the document appears in results

### Sample Test Queries

```sql
-- Test Arabic search
SELECT * FROM Documents WHERE FREETEXT((Content, Subject), N'مرحبا');

-- Test English search
SELECT * FROM Documents WHERE FREETEXT((Content, Subject), 'document');
```

## Troubleshooting

### Issue: Full-Text Search Not Available

**Symptoms**: Searches return no results or fall back to LIKE queries.

**Solutions**:
1. Verify FTS component is installed
2. Check catalog exists: `SELECT * FROM sys.fulltext_catalogs`
3. Check index population status: `SELECT * FROM sys.fulltext_index_population`

### Issue: Index Not Populating

**Symptoms**: New documents not appearing in search results.

**Solutions**:
1. Verify `CHANGE_TRACKING = AUTO` is set
2. Manual population: `ALTER FULLTEXT INDEX ON Documents START FULL POPULATION`
3. Check for errors in population status

### Issue: Arabic Text Not Matching

**Symptoms**: Arabic searches return no results.

**Solutions**:
1. Verify Arabic language (1025) is installed on SQL Server
2. Use Unicode literals: `N'مرحبا'` (note the N prefix)
3. Check document content is stored as NVARCHAR

## Performance Considerations

- Full-text indexes are maintained asynchronously
- Large initial populations may take time
- Consider `CHANGE_TRACKING = MANUAL` for bulk imports

## Related Files

- Migration: `src/EcsFileNet.Desktop/Data/Migrations/*_AddFullTextSearch.cs`
- Service: `src/EcsFileNet.Desktop/Services/SearchService.cs`
- Interface: `src/EcsFileNet.Desktop/Services/ISearchService.cs`
