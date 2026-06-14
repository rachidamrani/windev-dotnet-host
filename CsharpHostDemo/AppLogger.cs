using System;
using System.IO;
using System.Text;
using System.Threading;

namespace WindevCsharpHostDemo
{
    internal static class AppLogger
    {
        private static readonly object Sync = new object();

        internal static void Write(string fileName, string message)
        {
            TryWrite(fileName, message);
        }

        internal static bool TryWrite(string fileName, string message)
        {
            var line = string.Format(
                "[{0:yyyy-MM-dd HH:mm:ss}] {1}{2}",
                DateTime.Now,
                message,
                Environment.NewLine);

            lock (Sync)
            {
                for (var attempt = 0; attempt < 3; attempt++)
                {
                    try
                    {
                        var path = AppPaths.GetLogFilePath(fileName);
                        using (var stream = new FileStream(
                            path,
                            FileMode.Append,
                            FileAccess.Write,
                            FileShare.ReadWrite))
                        using (var writer = new StreamWriter(stream, Encoding.UTF8))
                        {
                            writer.Write(line);
                        }

                        return true;
                    }
                    catch (IOException)
                    {
                        if (attempt == 2)
                        {
                            return false;
                        }

                        Thread.Sleep(50);
                    }
                }
            }

            return false;
        }
    }
}
