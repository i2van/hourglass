using System;
using System.IO;
using System.Threading.Tasks;

using Hourglass.Extensions;

namespace Hourglass.Tests;

/// <summary>
/// Contains tests for the <see cref="PathExtensions"/> class.
/// </summary>
public sealed class PathExtensionsTest
{
    private string _baseDirectory = null!;
    private string _appPath = null!;

    /// <summary>
    /// Creates the base directory with the app file.
    /// </summary>
    [Before(Test)]
    public void Initialize()
    {
        _baseDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        _appPath = Path.Combine(_baseDirectory, "Tools", "app.cmd");

        Directory.CreateDirectory(Path.GetDirectoryName(_appPath)!);
        File.WriteAllText(_appPath, string.Empty);
    }

    /// <summary>
    /// Deletes the base directory.
    /// </summary>
    [After(Test)]
    public void Cleanup() =>
        Directory.Delete(_baseDirectory, true);

    /// <summary>
    /// Tests that <see cref="PathExtensions.GetAppFullPath(string, string, bool)"/> resolves the existing app path relative
    /// to the base directory, or as is if it is absolute.
    /// </summary>
    /// <param name="path">The app path.</param>
    [Test]
    [Arguments(@"Tools\app.cmd")]
    [Arguments(@" ""Tools\app.cmd"" ")]
    [Arguments(@".\Tools\..\Tools\app.cmd")]
    public async Task GetAppFullPathResolvesRelativePath(string path)
    {
        // Act & Assert
        await Assert.That(PathExtensions.GetAppFullPath(path, _baseDirectory)).IsEqualTo(_appPath);
        await Assert.That(PathExtensions.GetAppFullPath(_appPath, Path.GetTempPath())).IsEqualTo(_appPath);
    }

    /// <summary>
    /// Tests that <see cref="PathExtensions.GetAppFullPath(string, string, bool)"/> expands the environment variables.
    /// </summary>
    [Test]
    public async Task GetAppFullPathExpandsEnvironmentVariables()
    {
        // Arrange
        Environment.SetEnvironmentVariable("HOURGLASS_TEST_DIR", _baseDirectory);

        try
        {
            // Act & Assert
            await Assert.That(PathExtensions.GetAppFullPath(@"%HOURGLASS_TEST_DIR%\Tools\app.cmd", Path.GetTempPath())).IsEqualTo(_appPath);
        }
        finally
        {
            Environment.SetEnvironmentVariable("HOURGLASS_TEST_DIR", null);
        }
    }

    /// <summary>
    /// Tests that <see cref="PathExtensions.GetAppFullPath(string, string, bool)"/> returns <see langword="null"/> if the
    /// path is empty, invalid or the app does not exist.
    /// </summary>
    [Test]
    public async Task GetAppFullPathReturnsNullForMissingApp()
    {
        // Act & Assert
        foreach (string? path in new[] { null, string.Empty, "  ", "Tools", @"Tools\missing.cmd", "a|b" })
        {
            await Assert.That(PathExtensions.GetAppFullPath(path, _baseDirectory)).IsNull().Because(path ?? "null");
        }
    }

    /// <summary>
    /// Tests that <see cref="PathExtensions.GetAppFullPath(string, string, bool)"/> resolves the path of the missing
    /// app if the app does not have to exist.
    /// </summary>
    [Test]
    public async Task GetAppFullPathResolvesMissingAppIfNotMustExist()
    {
        // Act & Assert
        await Assert.That(PathExtensions.GetAppFullPath(@"""Tools\missing.cmd""", _baseDirectory, mustExist: false)).IsEqualTo(Path.Combine(_baseDirectory, "Tools", "missing.cmd"));
        await Assert.That(PathExtensions.GetAppFullPath("  ", _baseDirectory, mustExist: false)).IsNull();
    }

    /// <summary>
    /// Tests that <see cref="PathExtensions.IsBatchFile"/> detects the batch file by the extension of the normalized
    /// path the app is run with.
    /// </summary>
    /// <param name="path">The app path.</param>
    /// <param name="expected">The expected value.</param>
    [Test]
    [Arguments(@"Tools\app.cmd", true)]
    [Arguments(@" ""Tools\APP.BAT"" ", true)]
    [Arguments(@"Tools\app.cmd.", true)]
    [Arguments(@"Tools\app.cmd. .", true)]
    [Arguments(@"Tools\app.exe", false)]
    [Arguments(@"Tools\app.cmd.exe", false)]
    [Arguments("a|b.cmd", false)]
    [Arguments("  ", false)]
    public async Task IsBatchFile(string path, bool expected)
    {
        // Act & Assert
        await Assert.That(PathExtensions.IsBatchFile(path)).IsEqualTo(expected);
    }

    /// <summary>
    /// Tests that <see cref="PathExtensions.ToAppRelativePath(string, string)"/> returns the path relative to the
    /// base directory if the path is within it, or the path as is otherwise.
    /// </summary>
    [Test]
    public async Task ToAppRelativePathReturnsRelativePathWithinBaseDirectory()
    {
        // Arrange
        string outsidePath = Path.Combine($"{_baseDirectory}Other", "app.cmd");

        // Act & Assert
        await Assert.That(PathExtensions.ToAppRelativePath(_appPath, _baseDirectory)).IsEqualTo(@"Tools\app.cmd");
        await Assert.That(PathExtensions.ToAppRelativePath($"\"{_appPath}\"", $@"{_baseDirectory.ToUpperInvariant()}\")).IsEqualTo(@"Tools\app.cmd");
        await Assert.That(PathExtensions.ToAppRelativePath(outsidePath, _baseDirectory)).IsEqualTo(outsidePath);
        await Assert.That(PathExtensions.ToAppRelativePath(@" Tools\app.cmd ", _baseDirectory)).IsEqualTo(@"Tools\app.cmd");
        await Assert.That(PathExtensions.ToAppRelativePath(null, _baseDirectory)).IsEqualTo(string.Empty);
    }

    /// <summary>
    /// Tests that <see cref="PathExtensions.RemoveDirectories"/> removes the directories of the paths, keeping the file
    /// names and the rest of the text.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The expected text.</param>
    [Test]
    [Arguments("C:/Users/Alice Smith/report.txt", @"***\report.txt")]
    [Arguments("path=C:/x/y/z.cfg", @"path=***\z.cfg")]
    [Arguments(@"'C:\Users\James' Smith\private\file.txt'", @"'***\file.txt'")]
    [Arguments(@"Could not find file 'C:\Users\O'Brien\settings.xml'.", @"Could not find file '***\settings.xml'.")]
    [Arguments(@"Failed to read 'C:\Users\Alice\report.csv' (I/O error).", @"Failed to read '***\report.csv' (I/O error).")]
    [Arguments(@"'C:\a\b.txt' and 'D:\x\y.txt'", @"'***\b.txt' and '***\y.txt'")]
    [Arguments(@"""C:\Program Files\a b\c.exe"" args", @"""***\c.exe"" args")]
    [Arguments(@"'\\?\C:\Very\Long\f.txt'", @"'***\f.txt'")]
    [Arguments(@"at App.OnStartup(StartupEventArgs e) in C:\Users\Alice\src\App.xaml.cs:line 77", @"at App.OnStartup(StartupEventArgs e) in ***\App.xaml.cs:line 77")]
    [Arguments(@"see https://github.com/i2van/hourglass and \\server\share\f.txt", @"see https://github.com/i2van/hourglass and ***\f.txt")]
    public async Task RemoveDirectories(string text, string expected)
    {
        // Act & Assert
        await Assert.That(PathExtensions.RemoveDirectories(text)).IsEqualTo(expected);
    }
}
