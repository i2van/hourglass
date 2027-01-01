using System;
using System.IO;

namespace Hourglass.Extensions;

internal static class AssemblyExtensions
{
    public static string GetExecutableDirectoryName() =>
        Path.GetDirectoryName(Environment.ProcessPath) ?? ".";
}

