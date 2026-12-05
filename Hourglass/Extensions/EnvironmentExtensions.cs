// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EnvironmentExtensions.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;

using Microsoft.Win32;

namespace Hourglass.Extensions;

/// <summary>
/// Provides information about the current environment and platform.
/// </summary>
public static class EnvironmentExtensions
{
    /// <summary>
    /// Gets the Windows name, version and architecture, e.g. <c>Windows 11 10.0.26100.4652 (24H2) x64</c>.
    /// </summary>
    public static string WindowsVersion
    {
        get
        {
            Version version = Environment.OSVersion.Version;
            string? displayVersion = null;
            string? installationType = null;
            string? productName = null;
            int? updateBuildRevision = null;

            try
            {
                using RegistryKey? key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
                displayVersion = key?.GetValue("DisplayVersion") as string;
                installationType = key?.GetValue("InstallationType") as string;
                productName = key?.GetValue("ProductName") as string;
                updateBuildRevision = key?.GetValue("UBR") as int?;
            }
            catch (Exception ex) when (ex.CanBeHandled())
            {
                // The version is reported without the update details.
            }

            // The server editions share the build numbers with the desktop ones, but their product name is accurate,
            // unlike the Windows 11 one, which is reported as Windows 10.
            string name = installationType?.StartsWith("Server", StringComparison.OrdinalIgnoreCase) == true
                ? string.IsNullOrWhiteSpace(productName) ? "Windows Server" : productName!
                : version.Major == 10
                    ? version.Build >= 22000 ? "Windows 11" : "Windows 10"
                    : "Windows";
            string number = updateBuildRevision is { } revision
                ? $"{version.ToString(3)}.{revision}"
                : version.ToString(3);
            string feature = string.IsNullOrWhiteSpace(displayVersion) ? string.Empty : $" ({displayVersion})";

            return $"{name} {number}{feature} {OSArchitecture}";
        }
    }

    /// <summary>
    /// Gets the native architecture of the system, which is reported correctly for the process running under
    /// emulation, e.g. the x64 process on ARM64.
    /// </summary>
    private static string OSArchitecture
    {
        get
        {
            try
            {
                if (NativeMethods.IsWow64Process2((IntPtr)(-1) /* GetCurrentProcess() */, out _, out ushort nativeMachine))
                {
                    string? architecture = nativeMachine switch
                    {
                        0x014C /* IMAGE_FILE_MACHINE_I386 */  => "x86",
                        0x8664 /* IMAGE_FILE_MACHINE_AMD64 */ => "x64",
                        0x01C4 /* IMAGE_FILE_MACHINE_ARMNT */ => "ARM",
                        0xAA64 /* IMAGE_FILE_MACHINE_ARM64 */ => "ARM64",
                        _ => null
                    };

                    if (architecture is not null)
                    {
                        return architecture;
                    }
                }
            }
            catch (EntryPointNotFoundException)
            {
                // The function is not available before Windows 10, version 1511.
            }

            return RuntimeInformation.OSArchitecture.ToDisplayString();
        }
    }

    /// <summary>
    /// Gets the architecture of the current process, e.g. <c>x64</c> or <c>ARM64</c>.
    /// </summary>
    public static string ProcessArchitecture => RuntimeInformation.ProcessArchitecture.ToDisplayString();

    /// <summary>
    /// Returns the display string of the <see cref="Architecture"/>.
    /// </summary>
    /// <param name="architecture">An <see cref="Architecture"/>.</param>
    /// <returns>The display string of the <see cref="Architecture"/>.</returns>
    private static string ToDisplayString(this Architecture architecture) =>
        architecture switch
        {
            Architecture.X86 => "x86",
            Architecture.X64 => "x64",
            Architecture.Arm => "ARM",
            Architecture.Arm64 => "ARM64",
            _ => architecture.ToString()
        };

    /// <summary>
    /// Gets a value indicating whether the current environment and platform is Windows 10 or newer.
    /// </summary>
    public static bool IsWindows10OrNewer =>
        Environment.OSVersion.Platform == PlatformID.Win32NT
        && Environment.OSVersion.Version.Major >= 10;

    /// <summary>
    /// Gets a value indicating whether the current environment and platform is Windows 10 with a specified build
    /// or newer.
    /// </summary>
    /// <param name="build">A minimum Windows 10 build to use as a threshold.</param>
    /// <returns>A value indicating whether the current environment and platform is Windows 10 with a specified
    /// build or newer.</returns>
    public static bool IsWindows10BuildOrNewer(int build)
    {
        return Environment.OSVersion.Platform == PlatformID.Win32NT
               && Environment.OSVersion.Version.Major >= 10
               && Environment.OSVersion.Version.Build >= build;
    }
}