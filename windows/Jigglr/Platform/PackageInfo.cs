using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Jigglr.Platform
{
    /// <summary>Draait Jigglr als MSIX-pakket (Microsoft Store)? Dan regelt Windows installeren, bijwerken en opstarten.</summary>
    internal static class PackageInfo
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetCurrentPackageFullName(ref int packageFullNameLength, StringBuilder packageFullName);

        private static readonly Lazy<bool> packaged = new Lazy<bool>(() =>
        {
            try
            {
                int len = 0;
                // 15700 = APPMODEL_ERROR_NO_PACKAGE; 122 = ERROR_INSUFFICIENT_BUFFER (wel een pakket)
                return GetCurrentPackageFullName(ref len, null) != 15700;
            }
            catch (EntryPointNotFoundException) { return false; }
        });

        public static bool IsPackaged => packaged.Value;
    }
}
