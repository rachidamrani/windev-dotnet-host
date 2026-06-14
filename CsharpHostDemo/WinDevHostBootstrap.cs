using System;
using System.IO;
using System.Reflection;

namespace WindevCsharpHostDemo
{
    /// <summary>
    /// Classe statique pour initialiser le bootstrap du host .NET dans l'environnement WinDev.
    /// </summary>
    internal static class WinDevHostBootstrap
    {
        private static string _assemblyDirectory;
        private static bool _isInitialized;

        static WinDevHostBootstrap()
        {
            RegisterAssemblyResolve();
        }

        internal static void Initialize()
        {
            RegisterAssemblyResolve();
        }

        private static void RegisterAssemblyResolve()
        {
            if (_isInitialized)
            {
                return;
            }

            _assemblyDirectory = ResolveAssemblyDirectory();
            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
            _isInitialized = true;
        }

        private static string ResolveAssemblyDirectory()
        {
            var assembly = typeof(WinDevHostBootstrap).Assembly;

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

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            if (string.IsNullOrEmpty(_assemblyDirectory))
            {
                return null;
            }

            var assemblyName = new AssemblyName(args.Name).Name;
            var candidatePath = Path.Combine(_assemblyDirectory, assemblyName + ".dll");

            if (!File.Exists(candidatePath))
            {
                return null;
            }

            return Assembly.LoadFrom(candidatePath);
        }
    }
}
