using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Reflection;

namespace WindevCsharpHostDemo
{
    internal static class EmbeddedAppSettings
    {
        internal const string DevelopmentResourceName = "WindevCsharpHostDemo.appsettings.Development.json";

        internal static void AddDevelopmentJson(IConfigurationBuilder configuration)
        {
            var assembly = typeof(EmbeddedAppSettings).Assembly;
            using (var resourceStream = assembly.GetManifestResourceStream(DevelopmentResourceName))
            {
                if (resourceStream == null)
                {
                    throw new InvalidOperationException(
                        "Ressource embarquée introuvable : " + DevelopmentResourceName);
                }

                var memoryStream = new MemoryStream();
                resourceStream.CopyTo(memoryStream);
                memoryStream.Position = 0;
                configuration.AddJsonStream(memoryStream);
            }
        }
    }
}
