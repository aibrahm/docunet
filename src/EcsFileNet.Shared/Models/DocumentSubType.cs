namespace EcsFileNet.Shared.Models;

/// <summary>
/// Sub-type classification for documents.
/// </summary>
public enum DocumentSubType
{
    General = 0,        // عام
    Ministerial = 1,    // وزاري
    Authority = 2,      // هيئة
    Departmental = 3,   // إداري
    Circular = 4,       // تعميم
    Decision = 5,       // قرار
    Memo = 6,           // مذكرة
    Letter = 7          // خطاب
}
