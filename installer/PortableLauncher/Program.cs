using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

try
{
    using var payload = Assembly.GetExecutingAssembly().GetManifestResourceStream("VideoDownloader.zip")
        ?? throw new InvalidOperationException("免安裝版缺少內附檔案。");
    var id = Convert.ToHexString(SHA256.HashData(payload));
    payload.Position = 0;
    var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "VideoDownloader", "Portable");
    var package = Path.Combine(root, id);
    var executable = Path.Combine(package, "VideoDownloader.exe");

    using var gate = new Mutex(false, @"Local\VideoDownloader-Portable-" + id);
    try { gate.WaitOne(); }
    catch (AbandonedMutexException) { }
    try
    {
        if (!File.Exists(executable))
        {
            Directory.CreateDirectory(root);
            // Stage on the destination volume so publishing the extracted directory is atomic.
            var localStage = Path.Combine(root, ".extract-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(localStage);
            try
            {
                using var archive = new ZipArchive(payload, ZipArchiveMode.Read);
                archive.ExtractToDirectory(localStage);
                Directory.Move(Path.Combine(localStage, "VideoDownloader"), package);
            }
            finally { Directory.Delete(localStage, recursive: true); }
        }
    }
    finally { gate.ReleaseMutex(); }

    var launch = new ProcessStartInfo(executable) { WorkingDirectory = package };
    foreach (var argument in args) launch.ArgumentList.Add(argument);
    using var process = Process.Start(launch) ?? throw new InvalidOperationException("無法啟動 VideoDownloader。");
    RemoveStalePackages(root, id);
    return 0;
}
catch (Exception ex)
{
    MessageBox(IntPtr.Zero, ex.Message, "VideoDownloader", 0x10);
    return 1;
}

// Removes packages extracted by other portable versions, so each update does not leave ~450 MB behind.
// Best effort: a failure here must never block the launch that already succeeded.
static void RemoveStalePackages(string root, string currentId)
{
    try
    {
        foreach (var directory in Directory.EnumerateDirectories(root))
        {
            var name = Path.GetFileName(directory);
            try
            {
                if (name.StartsWith(".delete-", StringComparison.Ordinal))
                    Directory.Delete(directory, recursive: true);
                else if (name.StartsWith(".extract-", StringComparison.Ordinal) &&
                         Directory.GetCreationTimeUtc(directory) < DateTime.UtcNow.AddDays(-1))
                    Directory.Delete(directory, recursive: true);
                else if (IsPackageId(name) && !name.Equals(currentId, StringComparison.OrdinalIgnoreCase))
                    RemovePackage(root, directory, name);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
    catch (IOException) { }
    catch (UnauthorizedAccessException) { }
}

static void RemovePackage(string root, string directory, string id)
{
    // Holding that version's mutex keeps its launcher from extracting or starting it meanwhile.
    using var gate = new Mutex(false, @"Local\VideoDownloader-Portable-" + id);
    try { if (!gate.WaitOne(0)) return; }
    catch (AbandonedMutexException) { }

    string trash;
    try
    {
        if (IsRunningFrom(directory)) return;
        // Renaming first makes the removal all-or-nothing for that version's launcher:
        // an interrupted delete leaves only a .delete- folder, never a half-deleted package.
        trash = Path.Combine(root, ".delete-" + Guid.NewGuid().ToString("N"));
        Directory.Move(directory, trash);
    }
    finally { gate.ReleaseMutex(); }
    Directory.Delete(trash, recursive: true);
}

static bool IsPackageId(string name) => name.Length == 64 && name.All(Uri.IsHexDigit);

static bool IsRunningFrom(string directory)
{
    var prefix = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory)) + Path.DirectorySeparatorChar;
    foreach (var process in Process.GetProcessesByName("VideoDownloader"))
    {
        using (process)
        {
            try
            {
                if (process.MainModule?.FileName is { } path &&
                    path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            catch (Exception) { return true; } // Unknown owner: keep the folder rather than risk breaking it.
        }
    }
    return false;
}

[DllImport("user32.dll", CharSet = CharSet.Unicode)]
static extern int MessageBox(IntPtr window, string message, string caption, uint type);
