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
    return 0;
}
catch (Exception ex)
{
    MessageBox(IntPtr.Zero, ex.Message, "VideoDownloader", 0x10);
    return 1;
}

[DllImport("user32.dll", CharSet = CharSet.Unicode)]
static extern int MessageBox(IntPtr window, string message, string caption, uint type);
