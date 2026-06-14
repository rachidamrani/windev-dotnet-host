using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace WindevCsharpHostDemo
{
    internal sealed class DemoBackgroundService : BackgroundService
    {
        private const string LogFileName = "background_service.log";

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var tick = 0;
            AppLogger.Write(LogFileName, "Service de fond démarré.");

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(10_000, stoppingToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }

                    tick++;
                    AppLogger.Write(LogFileName, string.Format("Travail simulé en cours (tick #{0}).", tick));
                }
            }
            finally
            {
                AppLogger.Write(LogFileName, "Service de fond arrêté.");
            }
        }
    }
}
