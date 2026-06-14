using System;
using System.IO;
using System.Reflection;

namespace WindevCsharpHostDemo
{
    /// <summary>
    /// Classe statique pour gérer les chemins d'accès aux fichiers et répertoires de l'application.
    /// </summary>
    internal static class AppPaths
    {
        private static readonly Lazy<string> AppDirectory = new Lazy<string>(ResolveAppDirectory);

        internal static string TempDirectory
        {
            get
            {
                var path = Path.Combine(AppDirectory.Value, "temp");
                Directory.CreateDirectory(path);
                return path;
            }
        }

        internal static string GetLogFilePath(string fileName)
        {
            return Path.Combine(TempDirectory, fileName);
        }

        private static string ResolveAppDirectory()
        {
            var assembly = typeof(AppPaths).Assembly;

            var location = assembly.Location;
            if (!string.IsNullOrEmpty(location))
            {
                return Path.GetFullPath(Path.GetDirectoryName(location));
            }

            var codeBase = assembly.CodeBase;
            if (!string.IsNullOrEmpty(codeBase))
            {
                var uri = new Uri(codeBase);
                return Path.GetFullPath(Path.GetDirectoryName(uri.LocalPath));
            }

            return Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory);
        }
    }
}
