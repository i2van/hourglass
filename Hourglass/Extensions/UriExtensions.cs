using System;
using System.Diagnostics;

using Hourglass.Properties;

// ReSharper disable ExceptionNotDocumented

namespace Hourglass.Extensions;

internal static class UriExtensions
{
    public static readonly Uri FAQUri = new(Resources.FAQUrl);

    public static void Navigate(this Uri uri) =>
        Process.Start(new ProcessStartInfo(uri.IsAbsoluteUri ? uri.AbsoluteUri : uri.OriginalString) { UseShellExecute = true });
}
