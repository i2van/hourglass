using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Hourglass.Extensions;

/// <summary>
/// Resolves the paths of the apps relative to the Hourglass executable directory, and removes the directories of the
/// paths in a text.
/// </summary>
public static partial class PathExtensions
{
    [GeneratedRegex("""(["'])(?:\\\\\?\\(?:UNC\\|[A-Za-z]:\\)|[A-Za-z]:[/\\]|\\\\|/)(?:(?:(?!\1(?:[A-Za-z]:[/\\]|\\\\|/))(?:(?!\1(?:[\s.,;:)\]]|$))|(?=\1[^\r\n]*[/\\](?:(?!\1)[^/\\\r\n])*\1(?:[\s.,;:)\]]|$)))[^/\\\r\n])*[/\\])+""", RegexOptions.Multiline)]
    private static partial Regex QuotedPathRegex();

    [GeneratedRegex("""(?:(?<![A-Za-z0-9"'])(?:\\\\\?\\(?:UNC\\|[A-Za-z]:\\)|[A-Za-z]:[/\\]|\\\\)|(?<=^|[\s(])/)(?:[^"/\\:*?<>|\s](?:[^"/\\:*?<>|\r\n]*[^"/\\:*?<>|\s])?[/\\])+""", RegexOptions.Multiline)]
    private static partial Regex PathRegex();

    // Path.GetFullPath accepts the characters not allowed in the paths.
    private static readonly char[] InvalidPathChars = [.. Path.GetInvalidPathChars(), '"', '<', '>'];

    /// <summary>
    /// Returns the full path of the app file. Environment variables are expanded, and a relative path is resolved
    /// relative to the Hourglass executable directory.
    /// </summary>
    /// <param name="path">The absolute or relative app path.</param>
    /// <param name="mustExist">A value indicating whether the app file must exist.</param>
    /// <returns>The full path of the app file, or <see langword="null"/> if <paramref name="path"/> is empty,
    /// invalid or <paramref name="mustExist"/> is <see langword="true"/> and the file does not exist.</returns>
    public static string? GetAppFullPath(string? path, bool mustExist = true) =>
        GetAppFullPath(path, AssemblyExtensions.GetExecutableDirectoryName(), mustExist);

    /// <summary>
    /// Returns the full path of the app file. Environment variables are expanded, and a relative path is resolved
    /// relative to the <paramref name="baseDirectory"/>.
    /// </summary>
    /// <param name="path">The absolute or relative app path.</param>
    /// <param name="baseDirectory">The directory a relative path is relative to.</param>
    /// <param name="mustExist">A value indicating whether the app file must exist.</param>
    /// <returns>The full path of the app file, or <see langword="null"/> if <paramref name="path"/> is empty,
    /// invalid or <paramref name="mustExist"/> is <see langword="true"/> and the file does not exist.</returns>
    public static string? GetAppFullPath(string? path, string baseDirectory, bool mustExist = true)
    {
        string trimmedPath = Trim(path);

        if (trimmedPath.Length == 0)
        {
            return null;
        }

        try
        {
            string expandedPath = Environment.ExpandEnvironmentVariables(trimmedPath);

            if (expandedPath.IndexOfAny(InvalidPathChars) >= 0)
            {
                return null;
            }

            string fullPath = Path.GetFullPath(Path.Combine(baseDirectory, expandedPath));

            return !mustExist || File.Exists(fullPath) ? fullPath : null;
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            return null;
        }
    }

    /// <summary>
    /// Returns the path relative to the Hourglass executable directory if the path is within it, or the path as is
    /// otherwise.
    /// </summary>
    /// <param name="path">The app path.</param>
    /// <returns>The path relative to the Hourglass executable directory if the path is within it, or the path as is
    /// otherwise.</returns>
    public static string ToAppRelativePath(string? path) =>
        ToAppRelativePath(path, AssemblyExtensions.GetExecutableDirectoryName());

    /// <summary>
    /// Returns the path relative to the <paramref name="baseDirectory"/> if the path is within it, or the path as is
    /// otherwise.
    /// </summary>
    /// <param name="path">The app path.</param>
    /// <param name="baseDirectory">The directory the path is made relative to.</param>
    /// <returns>The path relative to the <paramref name="baseDirectory"/> if the path is within it, or the path as is
    /// otherwise.</returns>
    public static string ToAppRelativePath(string? path, string baseDirectory)
    {
        string trimmedPath = Trim(path);

        try
        {
            if (!Path.IsPathRooted(trimmedPath))
            {
                return trimmedPath;
            }

            string fullPath = Path.GetFullPath(trimmedPath);
            string fullBaseDirectory = $"{Path.GetFullPath(baseDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)}{Path.DirectorySeparatorChar}";

            return fullPath.StartsWith(fullBaseDirectory, StringComparison.OrdinalIgnoreCase)
                ? fullPath.Substring(fullBaseDirectory.Length)
                : fullPath;
        }
        catch (Exception ex) when (ex.CanBeHandled())
        {
            return trimmedPath;
        }
    }

    /// <summary>
    /// Returns a value indicating whether the app is a batch file run by the command processor.
    /// </summary>
    /// <remarks>
    /// The extension is taken from the full path, which is normalized as when the app is run, e.g., the trailing
    /// periods and spaces are removed.
    /// </remarks>
    /// <param name="path">The absolute or relative app path.</param>
    /// <returns><see langword="true"/> if the app has the <c>.bat</c> or <c>.cmd</c> extension, or <see
    /// langword="false"/> otherwise.</returns>
    public static bool IsBatchFile(string? path) =>
        Path.GetExtension(GetAppFullPath(path, mustExist: false))?.ToLowerInvariant() is ".bat" or ".cmd";

    /// <summary>
    /// Removes the directories of the paths in the text, keeping the file names.
    /// </summary>
    /// <remarks>
    /// The quoted paths end with the quote followed by a white space, a punctuation or the end of the line. The
    /// directories may contain the white spaces and the quotes, also followed by a white space if a directory
    /// separator and the closing quote follow, so the ambiguous paths lose more text rather than keep a directory.
    /// The other paths, such as in the stack frames, start after a parenthesis or a white space; the drive and network
    /// paths may start after any other character too, except for a letter or a digit. The URLs are not changed.
    /// </remarks>
    /// <param name="text">The text.</param>
    /// <returns>The text with the directories of the paths replaced with <c>***</c>.</returns>
    public static string RemoveDirectories(string text) =>
        PathRegex().Replace(QuotedPathRegex().Replace(text, @"$1***\"), @"***\");

    private static string Trim(string? path) =>
        (path ?? string.Empty).Trim().Trim('"').Trim();
}
