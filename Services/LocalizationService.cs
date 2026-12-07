using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;

namespace VideoDownloader.Services;

public sealed record LanguageOption(string Code, string NativeName)
{
    public override string ToString() => NativeName;
}

public static class LocalizationService
{
    public static readonly LanguageOption[] Languages =
    [
        new("zh-TW", "繁體中文"), new("en", "English"), new("id", "Bahasa Indonesia"),
        new("vi", "Tiếng Việt"), new("th", "ภาษาไทย"), new("ja", "日本語"),
        new("ko", "한국어"), new("zh-CN", "简体中文")
    ];

    private static readonly Dictionary<AvaloniaObject, OriginalText> Originals = new();
    public static string CurrentCode { get; private set; } = "en";

    public static string DetectSystemLanguage()
    {
        var name = CultureInfo.CurrentUICulture.Name;
        if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            return name.Contains("TW", StringComparison.OrdinalIgnoreCase) || name.Contains("HK", StringComparison.OrdinalIgnoreCase) || name.Contains("MO", StringComparison.OrdinalIgnoreCase) ? "zh-TW" : "zh-CN";
        foreach (var code in new[] { "id", "vi", "th", "ja", "ko", "en" })
            if (name.StartsWith(code, StringComparison.OrdinalIgnoreCase)) return code;
        return "en";
    }

    public static string Normalize(string? code) => Array.Exists(Languages, x => x.Code == code) ? code! : DetectSystemLanguage();

    public static void SetLanguage(string code)
    {
        CurrentCode = Normalize(code);
        var culture = CurrentCode switch { "zh-TW" => "zh-TW", "zh-CN" => "zh-CN", _ => CurrentCode };
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
    }

    public static string T(string source)
    {
        if (CurrentCode == "zh-TW") return source;
        return Translations.TryGetValue(source, out var row) && row.TryGetValue(CurrentCode, out var value) ? value : source;
    }

    public static string F(string source, params object[] args) => string.Format(CultureInfo.CurrentCulture, T(source), args);

    public static void Apply(Control root)
    {
        ApplyOne(root);
        foreach (var child in root.GetLogicalDescendants())
            if (child is AvaloniaObject value) ApplyOne(value);
    }

    private static void ApplyOne(AvaloniaObject value)
    {
        if (!Originals.TryGetValue(value, out var original))
        {
            original = new OriginalText(
                value is TextBlock text ? text.Text : null,
                value is ContentControl content && content.Content is string s ? s : null,
                value is TextBox box ? box.PlaceholderText : null,
                value is Control tooltipControl ? ToolTip.GetTip(tooltipControl) as string : null);
            Originals[value] = original;
        }
        if (value is TextBlock textBlock && original.Text is not null) textBlock.Text = T(original.Text);
        if (value is ContentControl contentControl && original.Content is not null) contentControl.Content = T(original.Content);
        if (value is TextBox textBox && original.Placeholder is not null) textBox.PlaceholderText = T(original.Placeholder);
        if (original.ToolTip is not null && value is Control control) ToolTip.SetTip(control, T(original.ToolTip));
    }

    private sealed record OriginalText(string? Text, string? Content, string? Placeholder, string? ToolTip);

    private static Dictionary<string, string> Row(string en, string id, string vi, string th, string ja, string ko, string zhCn) => new()
    { ["en"] = en, ["id"] = id, ["vi"] = vi, ["th"] = th, ["ja"] = ja, ["ko"] = ko, ["zh-CN"] = zhCn };

    private static readonly Dictionary<string, Dictionary<string, string>> Translations = new()
    {
        ["Universal Media Downloader"] = Row("Universal Media Downloader", "Pengunduh Media Universal", "Trình tải phương tiện đa năng", "เครื่องมือดาวน์โหลดสื่ออเนกประสงค์", "ユニバーサルメディアダウンローダー", "범용 미디어 다운로더", "全能媒体下载器"),
        ["下載核心待連接"] = Row("Download engine pending", "Mesin unduhan belum terhubung", "Đang chờ kết nối bộ tải", "กำลังรอเชื่อมต่อระบบดาวน์โหลด", "ダウンロードエンジン接続待ち", "다운로드 엔진 연결 대기", "下载核心等待连接"),
        ["重試"] = Row("Retry", "Coba lagi", "Thử lại", "ลองอีกครั้ง", "再試行", "다시 시도", "重试"),
        ["介面縮放"] = Row("Interface scale", "Skala antarmuka", "Tỷ lệ giao diện", "ขนาดส่วนติดต่อ", "画面の拡大率", "인터페이스 배율", "界面缩放"),
        ["關於 VideoDownloader"] = Row("About VideoDownloader", "Tentang VideoDownloader", "Giới thiệu VideoDownloader", "เกี่ยวกับ VideoDownloader", "VideoDownloader について", "VideoDownloader 정보", "关于 VideoDownloader"),
        ["下載完成"] = Row("Download complete", "Unduhan selesai", "Tải xuống hoàn tất", "ดาวน์โหลดเสร็จแล้ว", "ダウンロード完了", "다운로드 완료", "下载完成"),
        ["開啟檔案"] = Row("Open file", "Buka berkas", "Mở tệp", "เปิดไฟล์", "ファイルを開く", "파일 열기", "打开文件"),
        ["開啟下載資料夾"] = Row("Open download folder", "Buka folder unduhan", "Mở thư mục tải xuống", "เปิดโฟลเดอร์ดาวน์โหลด", "保存先フォルダーを開く", "다운로드 폴더 열기", "打开下载文件夹"),
        ["下載影片"] = Row("Download videos", "Unduh video", "Tải video", "ดาวน์โหลดวิดีโอ", "動画をダウンロード", "동영상 다운로드", "下载视频"),
        ["支援 YouTube、Facebook、Instagram、Threads、X／Twitter 等平台。"] = Row("Supports YouTube, Facebook, Instagram, Threads, X/Twitter, and more.", "Mendukung YouTube, Facebook, Instagram, Threads, X/Twitter, dan lainnya.", "Hỗ trợ YouTube, Facebook, Instagram, Threads, X/Twitter và nhiều nền tảng khác.", "รองรับ YouTube, Facebook, Instagram, Threads, X/Twitter และอื่น ๆ", "YouTube、Facebook、Instagram、Threads、X/Twitter などに対応。", "YouTube, Facebook, Instagram, Threads, X/Twitter 등을 지원합니다.", "支持 YouTube、Facebook、Instagram、Threads、X／Twitter 等平台。"),
        ["影片網址"] = Row("Video URL", "URL video", "URL video", "URL วิดีโอ", "動画 URL", "동영상 URL", "视频网址"),
        ["貼上"] = Row("Paste", "Tempel", "Dán", "วาง", "貼り付け", "붙여넣기", "粘贴"),
        ["等待網址"] = Row("Waiting for a URL", "Menunggu URL", "Đang chờ URL", "กำลังรอ URL", "URL を待っています", "URL 입력 대기 중", "等待网址"),
        ["貼上網址後將自動辨識來源平台"] = Row("Paste a URL to detect its platform automatically", "Tempel URL untuk mendeteksi platform secara otomatis", "Dán URL để tự động nhận diện nền tảng", "วาง URL เพื่อระบุแพลตฟอร์มโดยอัตโนมัติ", "URL を貼り付けると配信元を自動判別します", "URL을 붙여넣으면 플랫폼을 자동으로 인식합니다", "粘贴网址后将自动识别来源平台"),
        ["下載設定"] = Row("Download settings", "Pengaturan unduhan", "Cài đặt tải xuống", "การตั้งค่าดาวน์โหลด", "ダウンロード設定", "다운로드 설정", "下载设置"),
        ["下載格式"] = Row("Format", "Format unduhan", "Định dạng", "รูปแบบ", "形式", "형식", "下载格式"),
        ["影片畫質"] = Row("Video quality", "Kualitas video", "Chất lượng video", "คุณภาพวิดีโอ", "動画品質", "동영상 화질", "视频画质"),
        ["音訊品質"] = Row("Audio quality", "Kualitas audio", "Chất lượng âm thanh", "คุณภาพเสียง", "音質", "오디오 품질", "音频质量"),
        ["影片 · MP4"] = Row("Video · MP4", "Video · MP4", "Video · MP4", "วิดีโอ · MP4", "動画 · MP4", "동영상 · MP4", "视频 · MP4"),
        ["影片 · MKV"] = Row("Video · MKV", "Video · MKV", "Video · MKV", "วิดีโอ · MKV", "動画 · MKV", "동영상 · MKV", "视频 · MKV"),
        ["音訊 · MP3"] = Row("Audio · MP3", "Audio · MP3", "Âm thanh · MP3", "เสียง · MP3", "音声 · MP3", "오디오 · MP3", "音频 · MP3"),
        ["音訊 · WAV"] = Row("Audio · WAV", "Audio · WAV", "Âm thanh · WAV", "เสียง · WAV", "音声 · WAV", "오디오 · WAV", "音频 · WAV"),
        ["貼上網址後，將列出來源可用畫質。"] = Row("Paste a URL to see available quality options.", "Tempel URL untuk melihat pilihan kualitas yang tersedia.", "Dán URL để xem các mức chất lượng hiện có.", "วาง URL เพื่อดูตัวเลือกคุณภาพที่มี", "URL を貼り付けると利用可能な画質が表示されます。", "URL을 붙여넣으면 이용 가능한 화질이 표시됩니다.", "粘贴网址后，将列出来源可用画质。"),
        ["儲存位置"] = Row("Save to", "Simpan ke", "Lưu vào", "บันทึกไปยัง", "保存先", "저장 위치", "保存位置"),
        ["選擇資料夾"] = Row("Choose folder", "Pilih folder", "Chọn thư mục", "เลือกโฟลเดอร์", "フォルダーを選択", "폴더 선택", "选择文件夹"),
        ["下載紀錄"] = Row("Download history", "Riwayat unduhan", "Lịch sử tải xuống", "ประวัติการดาวน์โหลด", "ダウンロード履歴", "다운로드 기록", "下载记录"),
        ["目前沒有下載紀錄"] = Row("No download history yet", "Belum ada riwayat unduhan", "Chưa có lịch sử tải xuống", "ยังไม่มีประวัติการดาวน์โหลด", "ダウンロード履歴はまだありません", "아직 다운로드 기록이 없습니다", "目前没有下载记录"),
        ["點選紀錄即可開啟檔案或資料夾"] = Row("Select an item to open its file or folder", "Pilih item untuk membuka berkas atau foldernya", "Chọn một mục để mở tệp hoặc thư mục", "เลือกรายการเพื่อเปิดไฟล์หรือโฟลเดอร์", "項目を選択するとファイルやフォルダーを開けます", "항목을 선택하면 파일이나 폴더를 열 수 있습니다", "选择记录即可打开文件或文件夹"),
        ["影片資訊"] = Row("Video details", "Informasi video", "Thông tin video", "ข้อมูลวิดีโอ", "動画情報", "동영상 정보", "视频信息"),
        ["尚未取得影片"] = Row("No video loaded", "Video belum dimuat", "Chưa tải thông tin video", "ยังไม่ได้โหลดวิดีโอ", "動画はまだ読み込まれていません", "아직 동영상을 불러오지 않았습니다", "尚未获取视频"),
        ["等待影片網址"] = Row("Waiting for a video URL", "Menunggu URL video", "Đang chờ URL video", "กำลังรอ URL วิดีโอ", "動画 URL を待っています", "동영상 URL 입력 대기 중", "等待视频网址"),
        ["取得影片資訊後，標題、平台與時長將顯示於此。"] = Row("The title, platform, and duration will appear here.", "Judul, platform, dan durasi akan muncul di sini.", "Tiêu đề, nền tảng và thời lượng sẽ hiển thị tại đây.", "ชื่อ แพลตฟอร์ม และระยะเวลาจะแสดงที่นี่", "タイトル、配信元、再生時間がここに表示されます。", "제목, 플랫폼, 재생 시간이 여기에 표시됩니다.", "获取视频信息后，标题、平台与时长将显示在此。"),
        ["開始下載／加入佇列"] = Row("Download / Add to queue", "Unduh / Tambahkan ke antrean", "Tải xuống / Thêm vào hàng đợi", "ดาวน์โหลด / เพิ่มลงคิว", "ダウンロード／キューに追加", "다운로드 / 대기열에 추가", "开始下载／加入队列"),
        ["取消目前下載"] = Row("Cancel current download", "Batalkan unduhan saat ini", "Hủy lượt tải hiện tại", "ยกเลิกการดาวน์โหลดปัจจุบัน", "現在のダウンロードをキャンセル", "현재 다운로드 취소", "取消当前下载"),
        ["下載佇列"] = Row("Download queue", "Antrean unduhan", "Hàng đợi tải xuống", "คิวดาวน์โหลด", "ダウンロードキュー", "다운로드 대기열", "下载队列"),
        ["移除選取"] = Row("Remove selected", "Hapus yang dipilih", "Xóa mục đã chọn", "นำรายการที่เลือกออก", "選択項目を削除", "선택 항목 제거", "移除所选项"),
        ["下載進度"] = Row("Download progress", "Progres unduhan", "Tiến trình tải xuống", "ความคืบหน้าการดาวน์โหลด", "ダウンロード進捗", "다운로드 진행률", "下载进度"),
        ["尚未開始"] = Row("Not started", "Belum dimulai", "Chưa bắt đầu", "ยังไม่เริ่ม", "開始前", "시작 전", "尚未开始"),
        ["下載佔比"] = Row("Progress", "Kemajuan", "Tiến độ", "ความคืบหน้า", "進捗", "진행률", "下载进度"),
        ["速度"] = Row("Speed", "Kecepatan", "Tốc độ", "ความเร็ว", "速度", "속도", "速度"),
        ["已下載"] = Row("Downloaded", "Terunduh", "Đã tải", "ดาวน์โหลดแล้ว", "ダウンロード済み", "다운로드됨", "已下载"),
        ["剩餘時間"] = Row("Time remaining", "Sisa waktu", "Thời gian còn lại", "เวลาที่เหลือ", "残り時間", "남은 시간", "剩余时间"),
        ["檔案操作"] = Row("File actions", "Tindakan berkas", "Thao tác tệp", "การจัดการไฟล์", "ファイル操作", "파일 작업", "文件操作"),
        ["所在資料夾"] = Row("Show in folder", "Tampilkan di folder", "Hiển thị trong thư mục", "แสดงในโฟลเดอร์", "フォルダー内に表示", "폴더에서 보기", "所在文件夹"),
        ["移除選取紀錄"] = Row("Remove selected", "Hapus riwayat terpilih", "Xóa mục đã chọn", "ลบประวัติที่เลือก", "選択した履歴を削除", "선택 기록 제거", "移除所选记录"),
        ["清除全部紀錄"] = Row("Clear history", "Hapus semua riwayat", "Xóa toàn bộ lịch sử", "ล้างประวัติทั้งหมด", "履歴をすべて消去", "전체 기록 지우기", "清除全部记录"),
        ["Windows 桌面影音下載工具"] = Row("Media downloader for Windows", "Pengunduh media untuk Windows", "Trình tải đa phương tiện cho Windows", "เครื่องมือดาวน์โหลดสื่อสำหรับ Windows", "Windows 用メディアダウンローダー", "Windows용 미디어 다운로더", "Windows 桌面影音下载工具"),
        ["作者"] = Row("Author", "Pembuat", "Tác giả", "ผู้พัฒนา", "作者", "개발자", "作者"),
        ["更新日期"] = Row("Updated", "Tanggal pembaruan", "Ngày cập nhật", "วันที่อัปเดต", "更新日", "업데이트 날짜", "更新日期"),
        ["執行平台"] = Row("Platform", "Platform", "Nền tảng", "แพลตฟอร์ม", "プラットフォーム", "플랫폼", "运行平台"),
        ["技術資訊"] = Row("Technical information", "Informasi teknis", "Thông tin kỹ thuật", "ข้อมูลทางเทคนิค", "技術情報", "기술 정보", "技术信息"),
        ["讀取中…"] = Row("Loading…", "Memuat…", "Đang tải…", "กำลังโหลด…", "読み込み中…", "불러오는 중…", "读取中…"),
        ["僅檢查下載工具更新。"] = Row("Checks download-tool updates only.", "Hanya memeriksa pembaruan alat unduhan.", "Chỉ kiểm tra bản cập nhật công cụ tải xuống.", "ตรวจสอบเฉพาะอัปเดตเครื่องมือดาวน์โหลด", "ダウンロードツールの更新のみ確認します。", "다운로드 도구 업데이트만 확인합니다.", "仅检查下载工具更新。"),
        ["檢查更新"] = Row("Check for updates", "Periksa pembaruan", "Kiểm tra cập nhật", "ตรวจหาการอัปเดต", "更新を確認", "업데이트 확인", "检查更新"),
        ["複製資訊"] = Row("Copy details", "Salin informasi", "Sao chép thông tin", "คัดลอกข้อมูล", "情報をコピー", "정보 복사", "复制信息"),
        ["關閉"] = Row("Close", "Tutup", "Đóng", "ปิด", "閉じる", "닫기", "关闭")
        , ["正在檢查下載核心…"] = Row("Checking the download engine…", "Memeriksa mesin unduhan…", "Đang kiểm tra bộ tải xuống…", "กำลังตรวจสอบระบบดาวน์โหลด…", "ダウンロードエンジンを確認中…", "다운로드 엔진 확인 중…", "正在检查下载核心…")
        , ["取得影片資訊後，作者與時長將顯示於此。"] = Row("The author and duration will appear here after the video is loaded.", "Pembuat dan durasi akan muncul setelah video dimuat.", "Tác giả và thời lượng sẽ hiển thị sau khi tải thông tin video.", "ผู้สร้างและระยะเวลาจะแสดงหลังจากโหลดข้อมูลวิดีโอ", "動画情報の取得後、作者と再生時間が表示されます。", "동영상 정보를 불러오면 작성자와 재생 시간이 표시됩니다.", "获取视频信息后，作者与时长将显示在此。")
        , ["正在取得影片資訊…"] = Row("Loading video details…", "Memuat informasi video…", "Đang tải thông tin video…", "กำลังโหลดข้อมูลวิดีโอ…", "動画情報を取得中…", "동영상 정보 불러오는 중…", "正在获取视频信息…")
        , ["無法取得影片資訊"] = Row("Could not load video details", "Tidak dapat memuat informasi video", "Không thể tải thông tin video", "ไม่สามารถโหลดข้อมูลวิดีโอได้", "動画情報を取得できません", "동영상 정보를 불러올 수 없습니다", "无法获取视频信息")
        , ["請先輸入有效的影片網址"] = Row("Enter a valid video URL first", "Masukkan URL video yang valid terlebih dahulu", "Hãy nhập URL video hợp lệ trước", "โปรดป้อน URL วิดีโอที่ถูกต้องก่อน", "有効な動画 URL を入力してください", "올바른 동영상 URL을 먼저 입력하세요", "请先输入有效的视频网址")
        , ["請等待影片資訊載入，並選擇可用的品質"] = Row("Wait for the video details to load, then choose an available quality", "Tunggu informasi video dimuat, lalu pilih kualitas yang tersedia", "Hãy chờ tải thông tin video rồi chọn chất lượng khả dụng", "รอให้โหลดข้อมูลวิดีโอ แล้วเลือกคุณภาพที่ใช้ได้", "動画情報の読み込み後、利用可能な品質を選択してください", "동영상 정보를 불러온 후 이용 가능한 품질을 선택하세요", "请等待视频信息加载，并选择可用的质量")
        , ["請選擇完整的儲存路徑"] = Row("Choose a complete save path", "Pilih lokasi penyimpanan yang lengkap", "Hãy chọn đường dẫn lưu đầy đủ", "โปรดเลือกตำแหน่งบันทึกที่สมบูรณ์", "完全な保存先を選択してください", "전체 저장 경로를 선택하세요", "请选择完整的保存路径")
        , ["相同設定的網址已在佇列中"] = Row("This URL with the same settings is already queued", "URL dengan pengaturan yang sama sudah ada dalam antrean", "URL với cùng cài đặt đã có trong hàng đợi", "URL ที่ใช้การตั้งค่าเดียวกันอยู่ในคิวแล้ว", "同じ設定の URL はすでにキューにあります", "같은 설정의 URL이 이미 대기열에 있습니다", "相同设置的网址已在队列中")
        , ["加入下載佇列"] = Row("Add to download queue", "Tambahkan ke antrean", "Thêm vào hàng đợi", "เพิ่มลงคิวดาวน์โหลด", "ダウンロードキューに追加", "다운로드 대기열에 추가", "加入下载队列")
        , ["正在準備下載…"] = Row("Preparing download…", "Menyiapkan unduhan…", "Đang chuẩn bị tải xuống…", "กำลังเตรียมดาวน์โหลด…", "ダウンロードを準備中…", "다운로드 준비 중…", "正在准备下载…")
        , ["已取消下載"] = Row("Download canceled", "Unduhan dibatalkan", "Đã hủy tải xuống", "ยกเลิกการดาวน์โหลดแล้ว", "ダウンロードをキャンセルしました", "다운로드가 취소되었습니다", "已取消下载")
        , ["網址格式不正確"] = Row("Invalid URL", "Format URL tidak valid", "URL không hợp lệ", "รูปแบบ URL ไม่ถูกต้อง", "URL の形式が正しくありません", "URL 형식이 올바르지 않습니다", "网址格式不正确")
        , ["請輸入完整的 http:// 或 https:// 網址"] = Row("Enter a complete http:// or https:// URL", "Masukkan URL http:// atau https:// yang lengkap", "Hãy nhập URL http:// hoặc https:// đầy đủ", "ป้อน URL http:// หรือ https:// แบบเต็ม", "http:// または https:// から始まる完全な URL を入力してください", "http:// 또는 https://로 시작하는 전체 URL을 입력하세요", "请输入完整的 http:// 或 https:// 网址")
        , ["已辨識為 YouTube 網址"] = Row("YouTube URL detected", "URL YouTube terdeteksi", "Đã nhận diện URL YouTube", "ตรวจพบ URL ของ YouTube", "YouTube URL を認識しました", "YouTube URL로 인식했습니다", "已识别为 YouTube 网址")
        , ["已辨識為 Facebook 網址"] = Row("Facebook URL detected", "URL Facebook terdeteksi", "Đã nhận diện URL Facebook", "ตรวจพบ URL ของ Facebook", "Facebook URL を認識しました", "Facebook URL로 인식했습니다", "已识别为 Facebook 网址")
        , ["已辨識為 Instagram 網址"] = Row("Instagram URL detected", "URL Instagram terdeteksi", "Đã nhận diện URL Instagram", "ตรวจพบ URL ของ Instagram", "Instagram URL を認識しました", "Instagram URL로 인식했습니다", "已识别为 Instagram 网址")
        , ["已辨識為 Threads 網址"] = Row("Threads URL detected", "URL Threads terdeteksi", "Đã nhận diện URL Threads", "ตรวจพบ URL ของ Threads", "Threads URL を認識しました", "Threads URL로 인식했습니다", "已识别为 Threads 网址")
        , ["已辨識為 X / Twitter 網址"] = Row("X / Twitter URL detected", "URL X / Twitter terdeteksi", "Đã nhận diện URL X / Twitter", "ตรวจพบ URL ของ X / Twitter", "X / Twitter URL を認識しました", "X / Twitter URL로 인식했습니다", "已识别为 X / Twitter 网址")
        , ["其他網站"] = Row("Other website", "Situs lainnya", "Trang web khác", "เว็บไซต์อื่น", "その他のサイト", "기타 웹사이트", "其他网站")
        , ["將由下載核心確認此網址是否支援"] = Row("The download engine will check whether this URL is supported", "Mesin unduhan akan memeriksa apakah URL ini didukung", "Bộ tải xuống sẽ kiểm tra URL này có được hỗ trợ hay không", "ระบบดาวน์โหลดจะตรวจสอบว่ารองรับ URL นี้หรือไม่", "ダウンロードエンジンが対応可否を確認します", "다운로드 엔진이 이 URL의 지원 여부를 확인합니다", "将由下载核心确认此网址是否支持")
    };
}
