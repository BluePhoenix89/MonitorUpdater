using System;
using System.IO;
using Sample;

namespace Runner;

internal static class Program
{
    private static void Main()
    {
        // Create a small sandbox to demonstrate UpdateMonitor end-to-end.
        var baseDir = Path.Combine(Path.GetTempPath(), "MonitorUpdaterExam");
        var source = Path.Combine(baseDir, "source_updates");
        var target = Path.Combine(baseDir, "monitor_installation");

        if (Directory.Exists(baseDir)) Directory.Delete(baseDir, recursive: true);
        Directory.CreateDirectory(source);
        Directory.CreateDirectory(target);

        // Seed target with existing files
        File.WriteAllText(Path.Combine(target, "appsettings.json"), "{\n  \"value\": 1\n}");
        File.WriteAllText(Path.Combine(target, "readme.txt"), "old");

        // Create update package structure:
        // - .upd overwrites existing file
        // - .add adds a new file
        // - .del deletes a file
        File.WriteAllText(Path.Combine(source, "appsettings.json.upd"), "{\n  \"value\": 2\n}");
        File.WriteAllText(Path.Combine(source, "newfile.txt.add"), "hello");
        File.WriteAllText(Path.Combine(source, "readme.txt.del"), ""); // content not used

        Console.WriteLine("BaseDir: " + baseDir);
        Console.WriteLine("Calling UpdateMonitor(...)");
        MonitorUpdaterManagerSample.UpdateMonitor(source, target, "1.0.0");

        Console.WriteLine("\nRESULT FILES:");
        foreach (var f in Directory.GetFiles(target, "*.*", SearchOption.AllDirectories))
        {
            Console.WriteLine("- " + f.Replace(target + Path.DirectorySeparatorChar, ""));
        }

        Console.WriteLine("\nappsettings.json content:");
        Console.WriteLine(File.ReadAllText(Path.Combine(target, "appsettings.json")));
    }
}
