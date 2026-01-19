# Phase 6: Document Linking - Research

**Researched:** 2026-01-19
**Domain:** Document relationships, Arabic topic extraction, semantic similarity in .NET
**Confidence:** MEDIUM (mature .NET ecosystem but Arabic NLP requires careful approach)

<research_summary>
## Summary

Researched approaches for implementing document linking in a .NET/Avalonia desktop application with SQL Server. The phase requires three capabilities: (1) explicit parent-child linking for replies/responses, (2) automatic topic/keyword extraction from Arabic OCR text, and (3) semantic similarity suggestions for related documents.

**Key finding:** Arabic NLP is Python-dominant; .NET has limited native Arabic support. Two viable paths exist:

1. **Simple TF-IDF approach** (recommended for v1): Use basic TF-IDF keyword extraction with Arabic stop word removal and character normalization. Store keywords, match on common terms. Works offline, no ML models needed, good enough for government document similarity.

2. **Embedding approach** (future enhancement): Use ONNX models via Semantic Kernel for Arabic-supporting multilingual embeddings. SQL Server 2025/Azure SQL supports vector similarity, but current SQL Server 2022 does not have native vector support.

**Primary recommendation:** Start with TF-IDF + cosine similarity for keyword-based suggestions. Implement explicit parent-child linking with self-referencing EF Core model. Reserve embedding-based semantic search for Phase 12 or v2 if user feedback indicates need.
</research_summary>

<standard_stack>
## Standard Stack

### Core
| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| Entity Framework Core | 8.x | Self-referencing relationships | Already in project, handles parent-child well |
| TF-IDF (custom impl) | N/A | Keyword extraction | Simple, no dependencies, works offline |
| Arabic-Stopwords | N/A | Stop word list | 750+ Arabic stop words available |

### Supporting
| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| Microsoft.ML.OnnxRuntime | 1.17+ | Run embedding models | If semantic search needed |
| Microsoft.SemanticKernel.Connectors.Onnx | 1.26.0-alpha | ONNX embeddings | If semantic search needed |
| Build5Nines.SharpVector | latest | In-memory vector search | Lightweight vector DB for .NET |

### Alternatives Considered
| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| TF-IDF | ML.NET embeddings | Embeddings more accurate but require ONNX model deployment |
| Custom TF-IDF | Accord.NET TFIDF | Accord adds large dependency for simple feature |
| In-memory vectors | SQL Server vectors | SQL Server 2025 has vector support, but 2022 does not |

**Why TF-IDF for v1:**
- No external model files needed
- Works completely offline
- Simple to implement and debug
- Good enough for structured government documents
- Arabic keyword matching more predictable than semantic similarity
</standard_stack>

<architecture_patterns>
## Architecture Patterns

### Recommended Data Model

```
Documents
├── Id (PK)
├── ParentDocumentId (FK, nullable) -> Documents.Id
├── LinkType (enum: Reply, Related, Reference, Attachment)
├── ExtractedKeywords (JSON array or separate table)
└── ... other fields

DocumentLinks (for many-to-many relationships)
├── Id (PK)
├── SourceDocumentId (FK)
├── TargetDocumentId (FK)
├── LinkType (enum)
├── SimilarityScore (float, optional)
├── CreatedByUserId (FK)
└── CreatedAt
```

### Pattern 1: Self-Referencing Parent-Child (EF Core)
**What:** Single table with nullable parent reference for reply chains
**When to use:** Reply-to-original, attachment linking
**Example:**
```csharp
public class Document
{
    public int Id { get; set; }

    // Self-referencing for parent-child
    public int? ParentDocumentId { get; set; }
    public Document? ParentDocument { get; set; }
    public ICollection<Document> ChildDocuments { get; set; } = [];

    // Many-to-many for related docs
    public ICollection<DocumentLink> OutgoingLinks { get; set; } = [];
    public ICollection<DocumentLink> IncomingLinks { get; set; } = [];
}

// In DbContext OnModelCreating:
modelBuilder.Entity<Document>()
    .HasOne(d => d.ParentDocument)
    .WithMany(d => d.ChildDocuments)
    .HasForeignKey(d => d.ParentDocumentId)
    .OnDelete(DeleteBehavior.Restrict);
```

### Pattern 2: TF-IDF Keyword Extraction Service
**What:** Extract significant terms from document text for similarity matching
**When to use:** Auto-suggesting related documents
**Example:**
```csharp
public interface IKeywordExtractionService
{
    Task<IReadOnlyList<string>> ExtractKeywordsAsync(string text, int maxKeywords = 10);
    Task<double> CalculateSimilarityAsync(IReadOnlyList<string> keywords1, IReadOnlyList<string> keywords2);
}

public class TfIdfKeywordService : IKeywordExtractionService
{
    private readonly HashSet<string> _arabicStopWords;

    public async Task<IReadOnlyList<string>> ExtractKeywordsAsync(string text, int maxKeywords = 10)
    {
        // 1. Normalize Arabic text
        var normalized = NormalizeArabic(text);

        // 2. Tokenize
        var tokens = Tokenize(normalized);

        // 3. Remove stop words
        var filtered = tokens.Where(t => !_arabicStopWords.Contains(t));

        // 4. Calculate TF (term frequency)
        var tf = filtered.GroupBy(t => t)
            .ToDictionary(g => g.Key, g => (double)g.Count() / tokens.Count);

        // 5. Return top N by frequency (IDF requires corpus - simplify for single doc)
        return tf.OrderByDescending(kvp => kvp.Value)
            .Take(maxKeywords)
            .Select(kvp => kvp.Key)
            .ToList();
    }
}
```

### Pattern 3: Similarity Suggestion Flow
**What:** Background job calculates suggestions when document text changes
**When to use:** Populating "Related Documents" panel
**Example:**
```csharp
public class DocumentSimilarityService
{
    public async Task<IReadOnlyList<DocumentSuggestion>> GetSimilarDocumentsAsync(
        int documentId,
        int maxSuggestions = 5)
    {
        var doc = await _context.Documents
            .Include(d => d.ExtractedKeywords)
            .FirstAsync(d => d.Id == documentId);

        // Query documents with overlapping keywords
        var candidates = await _context.Documents
            .Where(d => d.Id != documentId)
            .Where(d => d.ExtractedKeywords.Any(k =>
                doc.ExtractedKeywords.Select(dk => dk.Keyword).Contains(k.Keyword)))
            .ToListAsync();

        // Score by Jaccard similarity of keyword sets
        return candidates
            .Select(c => new DocumentSuggestion
            {
                DocumentId = c.Id,
                Score = JaccardSimilarity(doc.ExtractedKeywords, c.ExtractedKeywords)
            })
            .OrderByDescending(s => s.Score)
            .Take(maxSuggestions)
            .ToList();
    }

    private double JaccardSimilarity(ICollection<Keyword> a, ICollection<Keyword> b)
    {
        var setA = a.Select(k => k.Keyword).ToHashSet();
        var setB = b.Select(k => k.Keyword).ToHashSet();
        var intersection = setA.Intersect(setB).Count();
        var union = setA.Union(setB).Count();
        return union == 0 ? 0 : (double)intersection / union;
    }
}
```

### Anti-Patterns to Avoid
- **Calculating similarity on every query:** Pre-compute and cache suggestions
- **Storing keywords as comma-separated string:** Use proper JSON or separate table for queryability
- **Deep recursive queries for parent chains:** Limit depth or use CTEs in SQL
- **Loading all documents for similarity:** Index keywords, query only candidates with overlap
</architecture_patterns>

<dont_hand_roll>
## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Arabic stop words | Custom stop word list | mohataher/arabic-stop-words (750 words) or linuxscout/arabicstopwords (13k) | Complete, maintained lists |
| Arabic character normalization | Manual regex replacements | Established patterns (أإآ→ا, ى→ي, etc.) | Well-documented edge cases |
| Self-referencing EF model | Custom SQL joins | EF Core conventions | Built-in support, simpler |
| Embedding models | Train from scratch | Pre-trained multilingual ONNX models | Arabic embeddings already exist |
| Vector similarity | Custom math | ONNX Runtime / Build5Nines.SharpVector | Optimized implementations |

**Key insight:** The hardest part of Arabic NLP is text normalization and stop word handling. Don't reinvent these - use established lists and patterns. The actual TF-IDF math is trivial compared to getting Arabic preprocessing right.
</dont_hand_roll>

<common_pitfalls>
## Common Pitfalls

### Pitfall 1: Arabic Character Normalization Inconsistency
**What goes wrong:** Same word stored/searched differently due to character variants
**Why it happens:** Arabic has multiple forms: أ/إ/آ/ا (Alif variants), ة/ه (Taa Marbuta vs Haa), ى/ي (Alif Maksura vs Ya)
**How to avoid:** Normalize ALL text (OCR output, search queries, keywords) through same function
**Warning signs:** Search misses obvious matches, keywords duplicated with slight variations
```csharp
// Required normalizations:
text = text.Replace('أ', 'ا').Replace('إ', 'ا').Replace('آ', 'ا'); // Alif variants
text = text.Replace('ة', 'ه'); // Taa Marbuta
text = text.Replace('ى', 'ي'); // Alif Maksura
text = Regex.Replace(text, @"[\u064B-\u0652]", ""); // Remove diacritics
```

### Pitfall 2: Stop Word List Too Aggressive or Too Weak
**What goes wrong:** Important terms removed OR noisy common words pollute results
**Why it happens:** Arabic stop word lists vary widely (100 to 13,000 words)
**How to avoid:** Start with medium list (500-750 words), tune based on results
**Warning signs:** All documents have same keywords, or suggestions make no sense

### Pitfall 3: Parent-Child Infinite Loops
**What goes wrong:** Document linked as its own parent, or circular A→B→A chains
**Why it happens:** UI allows selecting any document as parent
**How to avoid:** Validate before save: check target isn't self, check target's ancestor chain
**Warning signs:** Stack overflow on eager loading, infinite UI recursion

### Pitfall 4: N+1 Queries on Link Fetching
**What goes wrong:** Loading related documents triggers hundreds of queries
**Why it happens:** Lazy loading child documents without Include()
**How to avoid:** Always use .Include() for links, or use explicit loading
**Warning signs:** Slow document detail page, many SQL queries in logs

### Pitfall 5: Keyword Extraction on Every View
**What goes wrong:** Slow document loads, inconsistent suggestions
**Why it happens:** Computing keywords dynamically instead of storing
**How to avoid:** Extract keywords once on document create/update, store in DB
**Warning signs:** Same document shows different suggestions on each view
</common_pitfalls>

<code_examples>
## Code Examples

### Arabic Text Normalization
```csharp
// Source: Established Arabic NLP preprocessing patterns
public static class ArabicTextNormalizer
{
    private static readonly Regex DiacriticsRegex = new(@"[\u064B-\u0652]", RegexOptions.Compiled);
    private static readonly Regex TashkeelRegex = new(@"[\u0617-\u061A\u064B-\u0652]", RegexOptions.Compiled);

    public static string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        // Remove diacritics (tashkeel)
        text = DiacriticsRegex.Replace(text, "");

        // Normalize Alif variants to bare Alif
        text = text.Replace('أ', 'ا')
                   .Replace('إ', 'ا')
                   .Replace('آ', 'ا')
                   .Replace('ٱ', 'ا');

        // Normalize Taa Marbuta to Haa
        text = text.Replace('ة', 'ه');

        // Normalize Alif Maksura to Ya
        text = text.Replace('ى', 'ي');

        // Normalize Waw with Hamza
        text = text.Replace('ؤ', 'و');

        // Normalize Ya with Hamza
        text = text.Replace('ئ', 'ي');

        return text.Trim();
    }
}
```

### Simple TF-IDF Implementation
```csharp
// Source: Standard TF-IDF algorithm adapted for C#
public class SimpleKeywordExtractor
{
    private readonly HashSet<string> _stopWords;
    private static readonly Regex WordRegex = new(@"[\p{L}]+", RegexOptions.Compiled);

    public SimpleKeywordExtractor(IEnumerable<string> stopWords)
    {
        _stopWords = stopWords
            .Select(ArabicTextNormalizer.Normalize)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<KeywordScore> ExtractKeywords(string text, int maxKeywords = 10)
    {
        var normalized = ArabicTextNormalizer.Normalize(text);

        // Tokenize - extract word sequences
        var tokens = WordRegex.Matches(normalized)
            .Select(m => m.Value.ToLowerInvariant())
            .Where(t => t.Length > 2) // Skip very short words
            .Where(t => !_stopWords.Contains(t))
            .ToList();

        if (tokens.Count == 0) return [];

        // Calculate term frequency
        var termFreq = tokens
            .GroupBy(t => t)
            .ToDictionary(g => g.Key, g => (double)g.Count() / tokens.Count);

        // Return top keywords by frequency
        return termFreq
            .OrderByDescending(kvp => kvp.Value)
            .Take(maxKeywords)
            .Select(kvp => new KeywordScore(kvp.Key, kvp.Value))
            .ToList();
    }
}

public record KeywordScore(string Keyword, double Score);
```

### Document Link Validation
```csharp
// Source: EF Core hierarchical patterns
public class DocumentLinkValidator
{
    private readonly AppDbContext _context;

    public async Task<bool> CanLinkAsParentAsync(int childId, int proposedParentId)
    {
        // Cannot link to self
        if (childId == proposedParentId) return false;

        // Check if proposed parent is actually a descendant (would create cycle)
        var ancestorIds = new HashSet<int>();
        var currentId = (int?)proposedParentId;

        while (currentId.HasValue)
        {
            if (ancestorIds.Contains(currentId.Value))
                return false; // Cycle detected in existing data

            if (currentId.Value == childId)
                return false; // Would create cycle

            ancestorIds.Add(currentId.Value);

            currentId = await _context.Documents
                .Where(d => d.Id == currentId.Value)
                .Select(d => d.ParentDocumentId)
                .FirstOrDefaultAsync();
        }

        return true;
    }
}
```
</code_examples>

<sota_updates>
## State of the Art (2025-2026)

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| Keyword matching only | Semantic embeddings + keywords | 2023+ | Better similarity but more complex |
| Python-only Arabic NLP | ONNX models in .NET | 2024+ | Arabic NLP now viable in .NET |
| Custom vector DBs | SQL Server native vectors | SQL Server 2025 | Database can do similarity queries |
| Heavy ML dependencies | Semantic Kernel abstractions | 2024+ | Simpler ONNX integration |

**New tools/patterns to consider:**
- **Microsoft.SemanticKernel.Connectors.Onnx** (1.26.0-alpha): Run embedding models locally
- **SQL Server 2025 VECTOR type**: Native vector storage and VECTOR_DISTANCE function
- **Arabic Matryoshka Embeddings**: Nested embedding models achieving 83+ on STS17 benchmark
- **Build5Nines.SharpVector**: Lightweight in-memory vector DB for .NET

**Deprecated/outdated:**
- **Accord.NET for ML**: Less active, prefer ML.NET or Semantic Kernel
- **Custom TF-IDF implementations**: Many libraries exist, but most overkill for simple extraction
- **Word2Vec for Arabic**: Superseded by transformer-based embeddings (AraBERT, etc.)

**Important version note:** SQL Server vector support requires SQL Server 2025 or Azure SQL. Current deployment target (SQL Server on-premise, likely 2019/2022) does not have native vector support. For v1, use keyword-based matching or in-memory vector search.
</sota_updates>

<open_questions>
## Open Questions

1. **Arabic stemming necessity**
   - What we know: Stemming reduces words to roots, improving matches
   - What's unclear: Whether light stemming vs heavy stemming matters for government docs
   - Recommendation: Start without stemming (normalized keywords only), add if similarity quality poor

2. **Corpus-based IDF**
   - What we know: True TF-IDF needs IDF computed across all documents
   - What's unclear: How much IDF improves over pure TF for this document set
   - Recommendation: Start with TF-only (simpler), add IDF if common words pollute results

3. **Similarity threshold for suggestions**
   - What we know: Jaccard/cosine similarity returns 0-1 score
   - What's unclear: What threshold makes suggestions useful vs noisy
   - Recommendation: Start with 0.1 threshold, expose as admin setting for tuning

4. **Vector embedding model selection**
   - What we know: multilingual-e5-large and Arabic Matryoshka models support Arabic
   - What's unclear: Which performs best for formal Arabic government documents
   - Recommendation: Defer to v2; if needed, benchmark with sample documents first
</open_questions>

<sources>
## Sources

### Primary (HIGH confidence)
- [Microsoft Learn: EF Core One-to-Many Relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many) - Self-referencing pattern
- [Microsoft Learn: Semantic Kernel Embedding Generation](https://learn.microsoft.com/en-us/semantic-kernel/concepts/ai-services/embedding-generation/) - ONNX integration
- [GitHub: linuxscout/arabicstopwords](https://github.com/linuxscout/arabicstopwords) - 13,629 Arabic stop words
- [GitHub: mohataher/arabic-stop-words](https://github.com/mohataher/arabic-stop-words) - 750 curated stop words

### Secondary (MEDIUM confidence)
- [Medium: Arabic NLP Preprocessing Challenges](https://medium.com/@neri.vvo/arabic-nlp-how-to-overcome-challenges-in-preprocessing-ed56de0c43e2) - Normalization patterns verified against academic sources
- [Spot Intelligence: Arabic NLP Tutorial](https://spotintelligence.com/2023/10/29/arabic-nlp/) - Overview of tools
- [Build5Nines: SharpVector](https://build5nines.com/semantic-search-in-net-c-with-build5nines-sharpvector/) - .NET vector search library
- [GitHub: primaryobjects/TFIDF](https://github.com/primaryobjects/TFIDF) - C# TF-IDF reference implementation

### Tertiary (LOW confidence - needs validation during implementation)
- Arabic embedding model performance claims - benchmark numbers from Hugging Face leaderboards, may vary for government document domain
- SQL Server 2025 vector support - based on preview documentation, verify GA features
</sources>

<metadata>
## Metadata

**Research scope:**
- Core technology: EF Core relationships, TF-IDF keyword extraction
- Ecosystem: Arabic stop words, text normalization, ONNX embeddings
- Patterns: Self-referencing models, similarity scoring, background extraction
- Pitfalls: Arabic normalization, circular links, N+1 queries

**Confidence breakdown:**
- Standard stack: HIGH - EF Core well-documented, TF-IDF straightforward
- Architecture: HIGH - patterns from Microsoft docs and established practices
- Pitfalls: MEDIUM - Arabic-specific issues from NLP literature, not all verified in .NET
- Code examples: MEDIUM - adapted from various sources, not production-tested

**Research date:** 2026-01-19
**Valid until:** 2026-03-19 (60 days - stable domain, Arabic NLP evolving slowly)
</metadata>

---

*Phase: 06-document-linking*
*Research completed: 2026-01-19*
*Ready for planning: yes*
