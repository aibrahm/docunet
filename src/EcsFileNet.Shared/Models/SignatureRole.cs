namespace EcsFileNet.Shared.Models;

/// <summary>
/// Defines the roles that can sign documents, ordered by authority level.
/// </summary>
public enum SignatureRole
{
    /// <summary>
    /// Officer (موظف) - lowest authority level.
    /// </summary>
    Officer = 0,

    /// <summary>
    /// Department Head (رئيس قسم).
    /// </summary>
    DepartmentHead = 1,

    /// <summary>
    /// Director General (مدير عام).
    /// </summary>
    DirectorGeneral = 2,

    /// <summary>
    /// Minister (الوزير) - highest authority level.
    /// </summary>
    Minister = 3
}
