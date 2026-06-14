using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;
using WindevCsharpHostDemo.Services;
namespace WindevCsharpHostDemo
{
    /// <summary>
    /// Host .NET interne. Depuis WinDev, utiliser <see cref="Managers.WinDevHostManager"/>.
    /// </summary>
    internal sealed class WinDevHostRunner
    {
        private static readonly Lazy<WinDevHostRunner> _instance =
            new Lazy<WinDevHostRunner>(() => new WinDevHostRunner(), LazyThreadSafetyMode.ExecutionAndPublication);

        private static int _instanceCreated;

        internal static WinDevHostRunner Instance
        {
            get { return _instance.Value; }
        }

        private WinDevHostRunner()
        {
            if (Interlocked.Exchange(ref _instanceCreated, 1) == 1)
            {
                throw new InvalidOperationException("Une seule instance de WinDevHostRunner est autorisée.");
            }

            WinDevHostBootstrap.Initialize();
        }

        private readonly object _sync = new object();
        private object _host;
        private Task _hostTask;

        internal bool IsRunning { get; private set; }

        internal void Start()
        {
            WinDevHostBootstrap.Initialize();

            lock (_sync)
            {
                if (IsRunning)
                {
                    return;
                }

                try
                {
                    var host = Host.CreateDefaultBuilder()
                        .ConfigureAppConfiguration((_, configuration) =>
                        {
                            configuration.Sources.Clear();
                            EmbeddedAppSettings.AddDevelopmentJson(configuration);
                        })
                        .ConfigureServices(ConfigureServices)
                        .Build();

                    _host = host;
                    _hostTask = host.RunAsync();
                    IsRunning = true;
                }
                catch (Exception ex)
                {
                    WriteStartupLog("Start() ERREUR : " + ex);
                    throw;
                }
            }
        }

        internal void Stop()
        {
            WinDevHostBootstrap.Initialize();

            lock (_sync)
            {
                if (!IsRunning)
                {
                    return;
                }

                var host = (IHost)_host;

                try
                {
                    host.StopAsync().GetAwaiter().GetResult();
                    _hostTask?.GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    AppLogger.Write("windev_host_startup.log", "Stop() ERREUR : " + ex.Message);
                }
                finally
                {
                    host.Dispose();
                    _host = null;
                    _hostTask = null;
                    IsRunning = false;
                }
            }
        }

        internal T GetRequiredService<T>()
        {
            lock (_sync)
            {
                if (!IsRunning || _host == null)
                {
                    throw new InvalidOperationException("Le host n'est pas démarré. Appelez Start() avant.");
                }

                return ((IHost)_host).Services.GetRequiredService<T>();
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddHostedService<DemoBackgroundService>();
            services.AddSingleton<IFakeService, FakeService>();
            services.AddSingleton<IPostgresConnectionService, PostgresConnectionService>();
        }

        private static void WriteStartupLog(string message)
        {
            AppLogger.Write("windev_host_startup.log", message);
        }
    }
}
