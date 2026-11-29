using NUnit.Framework;

namespace SauceDemo.Tests.Utilities;

public static class Log
{
    public static string Info(string message) => Write("INFO", message);

    public static string Error(string message) => Write("ERROR", message);

    private static string Write(string level, string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] [T{Environment.CurrentManagedThreadId:00}] {message}";
        TestContext.Progress.WriteLine(line);
        return line;
    }
}
