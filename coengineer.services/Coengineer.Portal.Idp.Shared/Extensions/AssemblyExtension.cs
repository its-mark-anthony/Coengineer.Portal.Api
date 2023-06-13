using System;
using System.IO;
using System.Reflection;

namespace Coengineer.Portal.Idp.Shared
{
    public static class AssemblyExtension
    {
        public static string GetCurrentDirectory(this Assembly assembly)
        {
            var codeBase = assembly.Location;
            var uri = new UriBuilder(codeBase);
            var path = Uri.UnescapeDataString(uri.Path);
            return Path.GetDirectoryName(path);
        }
    }
}
