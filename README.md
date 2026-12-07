# VideoDownloader

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4.svg)
![Avalonia](https://img.shields.io/badge/Avalonia-12.1.2-8B5CF6.svg)
![Platform](https://img.shields.io/badge/Platform-Windows%20x64-0078D4.svg)
![Version](https://img.shields.io/badge/Version-1.1.1-blue.svg)
![Status](https://img.shields.io/badge/Status-Stable-10B981.svg)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

VideoDownloader 是一套 Windows 桌面影音下載工具。貼上網址後即可預覽影片資訊，選擇格式與畫質，下載成 MP4、MKV、MP3 或 WAV。

程式以 C#、.NET 10 與 Avalonia 12 開發，下載核心使用 [yt-dlp](https://github.com/yt-dlp/yt-dlp)，合併與轉檔使用 [FFmpeg](https://ffmpeg.org/)。

官方網站：<https://videodownloader.stack-base.com>

![VideoDownloader 1.1.0 主視窗](web-assets/VideoDownloader-screenshot-main-window.png)

## 為什麼使用 VideoDownloader

- **兩種發行方式**：安裝版啟動時自動準備工具，免安裝版內附 yt-dlp、FFmpeg 和 ffprobe。兩者都內附 .NET。
- **支援常見平台**：可辨識 YouTube、Facebook、Instagram、Threads、X／Twitter。Threads 分享連結與 Instagram 輪播貼文也能解析。
- **畫質選擇**：依來源實際提供的格式列出解析度，最高支援 4K／8K，預設選最高畫質。
- **純音訊輸出**：MP3 提供最佳音質（VBR）或 320／256／192／128／96 kbps；WAV 可選 16-bit 或 24-bit 及取樣率。
- **下載佇列**：下載中可繼續加入網址，佇列會逐筆執行，也可以移除等待中的項目或取消目前的下載。
- **下載紀錄**：保留最近 100 筆紀錄，可直接開啟檔案或所在資料夾。
- **不覆寫檔案**：遇到同名檔案時自動加上編號。
- **工具更新**：安裝版啟動時自動檢查，免安裝版可從「關於」手動檢查。更新失敗時沿用本機可用版本。
- **介面縮放**：右上角可選 100%、125%、150%、175% 或 200%，即時套用並保存。

> [!NOTE]
> 能否下載取決於 yt-dlp、來源提供的格式及存取權限。程式能辨識出平台，不代表該網址一定能下載。

## 開始使用

### 下載

點下表的檔名直接下載，或到 [Releases](https://github.com/bruce-yang-422/VideoDownloader/releases/latest) 查看 SHA256 校驗值。兩者功能相同，都內含 .NET，不需另外安裝。

| 版本 | 檔案 | 大小 | 適合 |
| --- | --- | --- | --- |
| 安裝版（推薦） | [`VideoDownloader-v1.1.1-Setup-x64.exe`](https://github.com/bruce-yang-422/VideoDownloader/releases/download/v1.1.1/VideoDownloader-v1.1.1-Setup-x64.exe) | 約 51 MB | 想要開始功能表捷徑、自動更新下載工具 |
| 免安裝版 | [`VideoDownloader-v1.1.1-Portable-x64.exe`](https://github.com/bruce-yang-422/VideoDownloader/releases/download/v1.1.1/VideoDownloader-v1.1.1-Portable-x64.exe) | 約 247 MB | 不想安裝、需要離線準備工具，或放在隨身碟使用 |

> [!WARNING]
> 兩個 EXE 都尚未進行程式碼簽署，Windows SmartScreen 可能顯示「無法辨識的發行者」。請確認檔案來自官方 Releases，再選擇「其他資訊」→「仍要執行」。

### 安裝版

1. 執行 `VideoDownloader-v1.1.1-Setup-x64.exe`。程式會安裝到 `%LOCALAPPDATA%\Programs\VideoDownloader`（約 230 MB），不需要系統管理員權限。
2. 從開始功能表或桌面捷徑開啟 VideoDownloader。
3. 第一次啟動會下載並驗證 yt-dlp 與 FFmpeg，之後每次啟動自動檢查更新。

### 免安裝版

雙擊 `VideoDownloader-v1.1.1-Portable-x64.exe` 即可啟動。第一次執行會把內附的主程式、.NET 和工具解開到 `%LOCALAPPDATA%\VideoDownloader\Portable\`（約 450 MB），之後直接啟動，工具準備可離線完成。要更新下載工具，請開啟「關於」並按「檢查更新」。

設定與下載紀錄和安裝版共用，同一台電腦上切換版本不會遺失。

### 下載影片

1. 啟動後等待右上角的工具狀態顯示就緒。安裝版第一次下載工具、免安裝版第一次解開檔案，都可能需要幾分鐘。
2. 貼上影片網址，程式會載入標題、作者、時長與縮圖。
3. 選擇格式（MP4／MKV／MP3／WAV）與畫質或音質。
4. 選擇儲存資料夾，按「開始下載」。
5. 完成後點「開啟檔案」或「開啟下載資料夾」。

預設儲存位置是 Windows「下載」資料夾中的 `VideoDownloader` 子資料夾。設定與下載紀錄存放在 `%LOCALAPPDATA%\VideoDownloader\`。

## 從原始碼建置

需要 [.NET 10 SDK](https://dotnet.microsoft.com/download)。

```powershell
git clone https://github.com/bruce-yang-422/VideoDownloader.git
cd VideoDownloader
dotnet restore
dotnet run --project VideoDownloader.csproj
```

如果要離線使用，請把 `yt-dlp.exe`、`ffmpeg.exe` 與 `ffprobe.exe` 放進執行目錄的 `Tools\` 資料夾。工具位置與更新流程的說明見 [Tools/README.md](Tools/README.md)。

### 建立安裝包

需要另外安裝 [Inno Setup 7](https://jrsoftware.org/isinfo.php)：

```powershell
dotnet restore -r win-x64
.\installer\build-installer.ps1
```

安裝包會輸出到 `artifacts/installer/`。若 `iscc.exe` 不在 PATH，可用 `-Iscc` 參數指定路徑：

```powershell
.\installer\build-installer.ps1 -Iscc 'C:\Program Files\Inno Setup 7\ISCC.exe'
```

版本號統一由 `VideoDownloader.csproj` 的 `<Version>` 設定，封裝腳本會讀取這個值作為安裝包的版本與檔名。

> [!TIP]
> 若建置時出現 `AvaloniaStatsTask` 無法寫入的錯誤，可加上 `-p:UsedAvaloniaProducts=` 參數。

### 建立免安裝 EXE

```powershell
.\installer\build-portable.ps1
```

封裝時會下載並驗證當時的穩定版工具，輸出至 `artifacts/portable/`。

### 執行測試

```powershell
# 關於視窗與主視窗版面（Avalonia Headless）
dotnet run --project Tests/AboutSmoke -p:UsedAvaloniaProducts= -- Tools/yt-dlp.exe

# yt-dlp 更新流程
dotnet run --project Tests/UpdaterSmoke -- Tools/yt-dlp.exe

# 下載、轉檔、音軌辨識、紀錄與 FFmpeg 安裝
dotnet run --project Tests/WorkflowSmoke -- Tools/yt-dlp.exe C:/ffmpeg/bin

# Threads 解析器（需要 Python 與 yt-dlp 套件）
python -m unittest discover -s Tests/ThreadsExtractor -v
```

參數分別是 yt-dlp 的路徑，以及 FFmpeg／ffprobe 所在的資料夾，請依本機環境調整。

## 專案結構

```text
VideoDownloader/
├── Views/          主視窗與關於視窗
├── ViewModels/     ViewModel 基礎類別
├── Services/       下載、佇列、工具安裝與更新、使用者資料
├── Assets/         Logo 與平台圖示
├── web-assets/     官網 CSS、預覽圖、網站圖示與社群分享素材
├── Tools/          Threads 解析器（yt-dlp 外掛）與可選的離線工具
├── installer/      Inno Setup 腳本、免安裝版啟動器與封裝腳本
└── Tests/          冒煙測試與 Threads 解析器單元測試
```

完整檔案清單見 [project_structure.txt](project_structure.txt)。

## 版本紀錄

**1.1.1（2026-12-07）**

- 新增免安裝版：單一 EXE，內附 yt-dlp、FFmpeg 與 ffprobe。
- 新增介面縮放（100%–200%），即時套用並保存。
- 安裝版會一併檢查並更新 FFmpeg／ffprobe，相同版本不重複下載。
- 更新 Logo 與應用程式圖示。

**1.0.0（2026-09-10）**

- 首個正式版。

完整說明與下載檔請見 [Releases](https://github.com/bruce-yang-422/VideoDownloader/releases)。

## 已知限制

- 目前只提供 Windows x64 版本。
- 尚未支援 Cookie 或瀏覽器登入，私人或需要登入的內容可能無法下載。
- 多項貼文只下載第一個可用的影音，不支援圖片下載或整則貼文批次下載。
- 關閉程式後不會保留等待中的佇列，也不支援暫停、續傳或同時下載多個項目。
- Threads 解析依賴公開頁面的資料結構，網站改版後可能需要更新程式。

## 取得協助

- 遇到問題或想提出建議，請到 [Issues](https://github.com/bruce-yang-422/VideoDownloader/issues) 回報。
- 回報時建議附上「關於」視窗中「複製資訊」的內容。這段內容只包含產品版本與作業系統資訊，不含下載網址或紀錄。
- 常見問題請參考[官方網站](https://videodownloader.stack-base.com)。

## 維護者

由 **Bruce Yang** 開發與維護。

本專案使用 [yt-dlp](https://github.com/yt-dlp/yt-dlp)、[FFmpeg](https://ffmpeg.org/)（Windows 建置來自 [Gyan.dev](https://github.com/GyanD/codexffmpeg/releases)）與 [Avalonia](https://avaloniaui.net/)，各自依其授權條款使用。請只下載你有權使用的內容，並遵守各平台的服務條款。

## 授權

本專案以 [MIT 授權](LICENSE)釋出。
