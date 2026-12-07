using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace VideoDownloader.Services;

internal static class ToolDistribution
{
    internal static string ToolsDirectory => Path.Combine(AppContext.BaseDirectory, "Tools");
    internal static bool IsPortable => File.Exists(Path.Combine(AppContext.BaseDirectory, "portable.mode"));
    internal static string PortableFfmpegDirectory => Path.Combine(ToolsDirectory, "ffmpeg");

    internal static async Task PreparePortablePackageAsync()
    {
        var result = await new YtDlpUpdateService().EnsureLatestAsync();
        if (!result.IsReady || result.Warning is not null)
            throw new InvalidOperationException(result.Warning ?? "無法準備 yt-dlp");
        var warning = await new FfmpegSetupService(destination: PortableFfmpegDirectory)
            .EnsureAsync(null, CancellationToken.None, checkUpdates: true);
        if (warning is not null) throw new InvalidOperationException(warning);
    }
}
