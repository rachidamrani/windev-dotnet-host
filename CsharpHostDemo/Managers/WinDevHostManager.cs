namespace WindevCsharpHostDemo.Managers
{
    /// <summary>
    /// Point d'entrée WinDev pour démarrer / arrêter le host .NET.
    /// </summary>
    public sealed class WinDevHostManager
    {
        private WinDevHostManager()
        {
        }

        public static bool IsRunning => WinDevHostRunner.Instance.IsRunning;

        public static void Start()
        {
            WinDevHostRunner.Instance.Start();
        }

        public static void Stop()
        {
            WinDevHostRunner.Instance.Stop();
        }
    }
}
