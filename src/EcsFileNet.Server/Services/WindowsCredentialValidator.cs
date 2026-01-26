using System.Runtime.InteropServices;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Validates Windows credentials using the LogonUser API.
/// Only works on Windows platforms.
/// </summary>
public static class WindowsCredentialValidator
{
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool LogonUser(
        string lpszUsername,
        string lpszDomain,
        string lpszPassword,
        int dwLogonType,
        int dwLogonProvider,
        out IntPtr phToken);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr handle);

    private const int LOGON32_LOGON_NETWORK = 3;
    private const int LOGON32_PROVIDER_DEFAULT = 0;

    /// <summary>
    /// Validates Windows credentials against Active Directory.
    /// </summary>
    /// <param name="username">The username to validate.</param>
    /// <param name="password">The password to validate.</param>
    /// <param name="domain">The domain (use "." for local machine).</param>
    /// <returns>True if credentials are valid, false otherwise.</returns>
    public static bool Validate(string username, string password, string? domain)
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return false;

        IntPtr token = IntPtr.Zero;
        try
        {
            bool success = LogonUser(
                username,
                domain ?? ".",
                password,
                LOGON32_LOGON_NETWORK,
                LOGON32_PROVIDER_DEFAULT,
                out token);

            return success;
        }
        finally
        {
            if (token != IntPtr.Zero)
                CloseHandle(token);
        }
    }
}
