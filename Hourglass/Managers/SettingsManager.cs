// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SettingsManager.cs" company="Chris Dziemborowicz">
//   Copyright (c) Chris Dziemborowicz. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.IO;

using Hourglass.Properties;

namespace Hourglass.Managers;

// ReSharper disable ExceptionNotDocumented

/// <summary>
/// Manages default settings.
/// </summary>
public sealed class SettingsManager : Manager
{
    /// <summary>
    /// Singleton instance of the <see cref="SettingsManager"/> class.
    /// </summary>
    public static readonly SettingsManager Instance = new();

    /// <summary>
    /// Prevents a default instance of the <see cref="SettingsManager"/> class from being created.
    /// </summary>
    private SettingsManager()
    {
    }

    /// <summary>
    /// Gets a value indicating whether no settings file existed when the application was initialized.
    /// </summary>
    public static bool IsFirstRun { get; private set; }

    /// <summary>
    /// Occurs when the settings are saved, but not if saving fails, e.g., the ignored error of a read-only settings file.
    /// </summary>
    public event EventHandler? Saved;

    /// <inheritdoc />
    public override void Initialize()
    {
        IsFirstRun = !File.Exists(GetSettingsFilePath());

        if (Settings.Default.UpgradeRequired)
        {
            Settings.Default.Upgrade();
            Settings.Default.UpgradeRequired = false;
            TrySave();
        }
    }

    /// <inheritdoc />
    public override void Persist()
    {
        TrySave();
    }

    private void TrySave()
    {
        try
        {
            Settings.Default.Save();
        }
        catch (UnauthorizedAccessException) when (Settings.Default.IgnoreSettingsWriteErrors)
        {
            // Ignore errors when the settings file is read-only.
            return;
        }

        Saved?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Returns the path to the settings file.
    /// </summary>
    /// <returns>The path to the settings file.</returns>
    public static string GetSettingsFilePath() =>
        PortableSettingsProvider.GetSettingsFilePath();
}