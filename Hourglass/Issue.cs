using System;
using System.Runtime.InteropServices;

using Hourglass.Extensions;
using Hourglass.Windows;

namespace Hourglass;

/// <summary>
/// Creates the URLs of the new Hourglass issues.
/// </summary>
internal static class Issue
{
    /// <summary>
    /// Gets the edition of Hourglass shown after the version in the new issue.
    /// </summary>
    private static string Edition =>
#if PORTABLE
        " Portable";
#else
        string.Empty;
#endif

    /// <summary>
    /// Gets the start of the new issue body: the empty lines for the issue description and the horizontal line,
    /// followed by the table of the Hourglass, Windows and .NET versions.
    /// </summary>
    public static string BodyHeader => $"""


        ---
        | Component | Version |
        |-----------|---------|
        | Hourglass | {AboutDialog.Version}{Edition} {EnvironmentExtensions.ProcessArchitecture} |
        | Windows   | {EnvironmentExtensions.WindowsVersion} |
        | .NET      | {RuntimeInformation.FrameworkDescription} |
        """;

    /// <summary>
    /// Returns the URL of the new issue with the title and the body.
    /// </summary>
    /// <param name="title">The issue title.</param>
    /// <param name="body">The issue body.</param>
    /// <returns>The URL of the new issue.</returns>
    public static string GetUrl(string title, string body) =>
        $"{Urls.NewIssue}?title={Uri.EscapeDataString(title)}&body={Uri.EscapeDataString(body)}";
}
