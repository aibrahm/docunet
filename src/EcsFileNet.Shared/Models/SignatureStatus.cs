namespace EcsFileNet.Shared.Models;

/// <summary>
/// Represents the status of a signature request on a document.
/// </summary>
public enum SignatureStatus
{
    /// <summary>
    /// Awaiting signature.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Signature has been captured.
    /// </summary>
    Signed = 1,

    /// <summary>
    /// Signer declined to sign.
    /// </summary>
    Rejected = 2,

    /// <summary>
    /// Signature request has expired.
    /// </summary>
    Expired = 3
}
