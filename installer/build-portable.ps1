param(
    [ValidateSet('Release', 'Debug')]
    [string] $Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$projectPath = Join-Path $root 'VideoDownloader.csproj'
[xml] $project = Get-Content -LiteralPath $projectPath -Raw
$version = [string] $project.Project.PropertyGroup.Version
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw '專案 Version 必須使用 major.minor.patch 格式。' }

$output = Join-Path $root 'artifacts\portable'
$stage = Join-Path $output ([Guid]::NewGuid().ToString('N'))
$publish = Join-Path $stage 'VideoDownloader'
$archive = Join-Path $stage "VideoDownloader-v$version-Portable-x64.zip"
$destination = Join-Path $output "VideoDownloader-v$version-Portable-x64.exe"
$launcher = Join-Path $PSScriptRoot 'PortableLauncher\PortableLauncher.csproj'
$launcherOutput = Join-Path $stage 'launcher'
New-Item -ItemType Directory -Path $publish -Force | Out-Null
try {
    dotnet publish $projectPath -c $Configuration -r win-x64 --self-contained true -p:UsedAvaloniaProducts= -o $publish
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish 失敗：$LASTEXITCODE" }

    New-Item -ItemType File -Path (Join-Path $publish 'portable.mode') | Out-Null
    $app = Join-Path $publish 'VideoDownloader.exe'
    $process = Start-Process -FilePath $app -ArgumentList '--prepare-portable-package' -WindowStyle Hidden -Wait -PassThru
    if ($process.ExitCode -ne 0) {
        $errorFile = Join-Path $publish 'package-error.txt'
        if (Test-Path -LiteralPath $errorFile) { throw (Get-Content -LiteralPath $errorFile -Raw) }
        throw "無法準備免安裝版工具：$($process.ExitCode)"
    }

    Compress-Archive -LiteralPath $publish -DestinationPath $archive
    dotnet publish $launcher -c $Configuration -r win-x64 --self-contained true -p:PublishSingleFile=true "-p:Version=$version" "-p:PayloadPath=$archive" -o $launcherOutput
    if ($LASTEXITCODE -ne 0) { throw "免安裝啟動程式建置失敗：$LASTEXITCODE" }
    Move-Item -LiteralPath (Join-Path $launcherOutput 'PortableLauncher.exe') -Destination $destination -Force
    Get-FileHash -LiteralPath $destination -Algorithm SHA256
}
finally {
    $resolvedStage = (Resolve-Path -LiteralPath $stage).Path
    $resolvedOutput = (Resolve-Path -LiteralPath $output).Path
    if ([IO.Path]::GetDirectoryName($resolvedStage) -eq $resolvedOutput) {
        Remove-Item -LiteralPath $resolvedStage -Recurse -Force
    }
}
