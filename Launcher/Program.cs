using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading;

namespace FontExtractor.Launcher;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var tempRoot = Path.Combine(Path.GetTempPath(), "FontExtractor_Temp");
        Directory.CreateDirectory(tempRoot);

        CleanupOrphanSessions(tempRoot);

        var sessionDir = Path.Combine(tempRoot, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(sessionDir);

        FileStream? lockStream = null;
        try
        {
            var lockPath = Path.Combine(sessionDir, ".lock");
            lockStream = new FileStream(lockPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None);

            if (!ExtractPayload(assembly, sessionDir))
                return 1;

            var targetExe = Path.Combine(sessionDir, "FontExtractor.exe");
            if (!File.Exists(targetExe))
                return 2;

            var psi = new ProcessStartInfo
            {
                FileName = targetExe,
                WorkingDirectory = sessionDir,
                UseShellExecute = false
            };

            foreach (var arg in args)
            {
                psi.ArgumentList.Add(arg);
            }

            using var process = Process.Start(psi);
            if (process is null)
                return 3;

            process.WaitForExit();
            return process.ExitCode;
        }
        finally
        {
            lockStream?.Dispose();
            TryDeleteDirectoryWithRetry(sessionDir, 10, 250);
            TryDeleteIfEmpty(tempRoot);
        }
    }

    private static bool ExtractPayload(Assembly assembly, string destinationDir)
    {
        using var zipStream = assembly.GetManifestResourceStream("payload.zip");
        if (zipStream is null)
            return false;

        using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read);
        archive.ExtractToDirectory(destinationDir, overwriteFiles: true);
        return true;
    }

    private static void CleanupOrphanSessions(string tempRoot)
    {
        try
        {
            foreach (var dir in Directory.EnumerateDirectories(tempRoot))
            {
                var lockPath = Path.Combine(dir, ".lock");
                if (IsSessionLocked(lockPath))
                    continue;

                TryDeleteDirectoryWithRetry(dir, 2, 100);
            }
        }
        catch { }
    }

    private static bool IsSessionLocked(string lockPath)
    {
        if (!File.Exists(lockPath))
            return false;

        try
        {
            using var fs = new FileStream(lockPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            return false;
        }
        catch (IOException)
        {
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return true;
        }
    }

    private static void TryDeleteDirectoryWithRetry(string path, int maxAttempts, int delayMs)
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            if (!Directory.Exists(path))
                return;

            try
            {
                Directory.Delete(path, recursive: true);
                return;
            }
            catch
            {
                if (attempt + 1 < maxAttempts)
                    Thread.Sleep(delayMs);
            }
        }
    }

    private static void TryDeleteIfEmpty(string path)
    {
        try
        {
            if (Directory.Exists(path) && Directory.GetFileSystemEntries(path).Length == 0)
            {
                Directory.Delete(path, recursive: false);
            }
        }
        catch { }
    }
}