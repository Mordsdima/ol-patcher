namespace OpenLive.Xbl.Patcher;

using System;
using System.Runtime.InteropServices;

// slop yay
public static class TlsChecker
{
    private const int SECPKG_CRED_OUTBOUND = 2;
    private const uint SP_PROT_TLS1_2_CLIENT = 0x00000800;
    private const uint SCH_CRED_NO_DEFAULT_CREDS = 0x00000010;
    private const int SEC_E_OK = 0;

    [StructLayout(LayoutKind.Sequential)]
    private struct SECURITY_HANDLE
    {
        public IntPtr LowPart;
        public IntPtr HighPart;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SCHANNEL_CRED
    {
        public uint dwVersion;
        public uint cCreds;
        public IntPtr paCred;
        public IntPtr hRootStore;
        public uint cMappers;
        public IntPtr aphMappers;
        public uint cSupportedAlgs;
        public IntPtr palgSupportedAlgs;
        public uint grbitEnabledProtocols;
        public uint dwMinimumCipherStrength;
        public uint dwMaximumCipherStrength;
        public uint dwSessionLifespan;
        public uint dwFlags;
        public uint dwCredFormat;
    }

    [DllImport("secur32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int AcquireCredentialsHandle(
        string pszPrincipal,
        string pszPackage,
        int fCredentialUse,
        IntPtr pvLogonID,
        ref SCHANNEL_CRED pAuthData,
        IntPtr pGetKeyFn,
        IntPtr pvGetKeyArgument,
        out SECURITY_HANDLE phCredential,
        out long ptsExpiry);

    [DllImport("secur32.dll", SetLastError = true)]
    private static extern int FreeCredentialsHandle(ref SECURITY_HANDLE phCredential);

    public static bool IsOsTls12Enabled()
    {
        SCHANNEL_CRED cred = new SCHANNEL_CRED
        {
            dwVersion = 4, // SCHANNEL_CRED_VERSION
            grbitEnabledProtocols = SP_PROT_TLS1_2_CLIENT,
            dwFlags = SCH_CRED_NO_DEFAULT_CREDS
        };

        SECURITY_HANDLE hCred;

        var status = AcquireCredentialsHandle(
            null,
            "Microsoft Unified Security Protocol Provider",
            SECPKG_CRED_OUTBOUND,
            IntPtr.Zero,
            ref cred,
            IntPtr.Zero,
            IntPtr.Zero,
            out hCred,
            out _);

        if (status != SEC_E_OK) 
            return false;
        FreeCredentialsHandle(ref hCred);
        return true;
    }
}
