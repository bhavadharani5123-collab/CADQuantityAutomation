using System.IO;

namespace CADQuantityAutomation.Utils;

/// <summary>
/// Lightweight append-only file logger.
/// Writes timestamped entries to %TEMP%\CADQuantityAutomation.log.
/// </summary>
public static class Logger
{
    private static readonly string LogPath =
        Path.Combine(
            Path.GetTempPath(),
            "CADQuantityAutomation.log");

    public static void Info(string message) =>
        Write("INFO ", message);

    public static void Warning(string message) =>
        Write("WARN ", message);

    public static void Error(string message, Exception? ex = null)
    {
        Write("ERROR", message);

        if (ex != null)
            Write("ERROR", ex.ToString());
    }

    private static void Write(string level, string message)
    {
        try
        {
            string entry =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";

            File.AppendAllText(LogPath, entry + Environment.NewLine);
        }
        catch
        {
            // Logging must never crash the plugin.
        }
    }
}
