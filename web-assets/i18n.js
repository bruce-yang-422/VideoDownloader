(() => {
  'use strict';
  const languages = [
    ['zh-TW', '繁體中文'], ['en', 'English'], ['id', 'Bahasa Indonesia'], ['vi', 'Tiếng Việt'],
    ['th', 'ภาษาไทย'], ['ja', '日本語'], ['ko', '한국어'], ['zh-CN', '简体中文']
  ];
  const values = (en, id, vi, th, ja, ko, zhCN) => ({ en, id, vi, th, ja, ko, 'zh-CN': zhCN });
  const messages = {
    '主要導覽': values('Main navigation', 'Navigasi utama', 'Điều hướng chính', 'การนำทางหลัก', 'メインナビゲーション', '주요 탐색', '主导航'),
    '語言': values('Language', 'Bahasa', 'Ngôn ngữ', 'ภาษา', '言語', '언어', '语言'),
    'v1.1.1 新增免安裝版 · 免費開源': values('v1.1.1 now available as a portable app · Free and open source', 'v1.1.1 kini tersedia dalam versi portabel · Gratis dan sumber terbuka', 'v1.1.1 có thêm bản di động · Miễn phí, mã nguồn mở', 'v1.1.1 เพิ่มรุ่นพกพา · ฟรีและโอเพนซอร์ส', 'v1.1.1 ポータブル版を追加 · 無料・オープンソース', 'v1.1.1 포터블 버전 추가 · 무료 오픈 소스', 'v1.1.1 新增免安装版 · 免费开源'),
    '貼上連結，': values('Paste a link.', 'Tempel tautan.', 'Dán liên kết.', 'วางลิงก์', 'リンクを貼り付けて、', '링크를 붙여넣고,', '粘贴链接，'),
    '影片音訊': values('Video and audio', 'Video dan audio', 'Video và âm thanh', 'วิดีโอและเสียง', '動画も音声も', '동영상과 오디오를', '视频音频'),
    '一鍵下載。': values('One-click download.', 'Unduh dengan sekali klik.', 'Tải xuống chỉ với một cú nhấp.', 'ดาวน์โหลดได้ในคลิกเดียว', 'ワンクリックで保存。', '한 번에 다운로드하세요.', '一键下载。'),
    '下載安裝版': values('Download installer', 'Unduh versi instalasi', 'Tải bản cài đặt', 'ดาวน์โหลดตัวติดตั้ง', 'インストーラー版をダウンロード', '설치 버전 다운로드', '下载安装版'),
    '下載免安裝版': values('Download portable app', 'Unduh versi portabel', 'Tải bản di động', 'ดาวน์โหลดรุ่นพกพา', 'ポータブル版をダウンロード', '포터블 버전 다운로드', '下载免安装版'),
    '比較兩個版本': values('Compare editions', 'Bandingkan versi', 'So sánh hai phiên bản', 'เปรียบเทียบรุ่น', '2つの版を比較', '두 버전 비교', '比较两个版本'),
    '支援平台': values('Supported platforms', 'Platform yang didukung', 'Nền tảng được hỗ trợ', 'แพลตฟอร์มที่รองรับ', '対応サービス', '지원 플랫폼', '支持平台'),
    '一個流程，完成下載': values('One simple download flow', 'Satu alur untuk mengunduh', 'Một quy trình tải xuống đơn giản', 'ขั้นตอนเดียว ดาวน์โหลดเสร็จ', 'ひとつの流れでダウンロード', '하나의 흐름으로 다운로드', '一个流程，完成下载'),
    '自動取得影音資訊與可用格式，讓你用最少操作完成下載。': values('Video details and available formats are detected automatically, so you can download with fewer steps.', 'Informasi media dan format yang tersedia dideteksi otomatis agar unduhan selesai dengan lebih sedikit langkah.', 'Thông tin và định dạng khả dụng được tự động nhận diện, giúp bạn tải xuống với ít thao tác hơn.', 'ตรวจหาข้อมูลและรูปแบบที่ใช้ได้โดยอัตโนมัติ เพื่อให้ดาวน์โหลดได้ง่ายที่สุด', '動画情報と利用可能な形式を自動取得し、最小限の操作でダウンロードできます。', '미디어 정보와 이용 가능한 형식을 자동으로 확인해 최소한의 조작으로 다운로드합니다.', '自动获取影音信息与可用格式，让你用最少操作完成下载。'),
    '貼上連結即可開始': values('Just paste a link', 'Cukup tempel tautan', 'Chỉ cần dán liên kết', 'เพียงวางลิงก์', 'リンクを貼るだけ', '링크만 붙여넣으세요', '粘贴链接即可开始'),
    '選擇畫質與格式': values('Choose quality and format', 'Pilih kualitas dan format', 'Chọn chất lượng và định dạng', 'เลือกคุณภาพและรูปแบบ', '画質と形式を選択', '화질과 형식 선택', '选择画质与格式'),
    '儲存純音訊': values('Save audio only', 'Simpan audio saja', 'Chỉ lưu âm thanh', 'บันทึกเฉพาะเสียง', '音声のみ保存', '오디오만 저장', '保存纯音频'),
    '掌握即時進度': values('Track progress live', 'Pantau progres langsung', 'Theo dõi tiến trình trực tiếp', 'ติดตามความคืบหน้าแบบเรียลไทม์', '進捗をリアルタイム表示', '실시간 진행률 확인', '掌握实时进度'),
    '下載佇列與紀錄': values('Queue and history', 'Antrean dan riwayat', 'Hàng đợi và lịch sử', 'คิวและประวัติการดาวน์โหลด', 'キューと履歴', '대기열과 기록', '下载队列与记录'),
    '自動準備核心工具': values('Automatic tool setup', 'Penyiapan alat otomatis', 'Tự động chuẩn bị công cụ', 'เตรียมเครื่องมือโดยอัตโนมัติ', '必要なツールを自動準備', '핵심 도구 자동 준비', '自动准备核心工具'),
    'VideoDownloader 是什麼？': values('What is VideoDownloader?', 'Apa itu VideoDownloader?', 'VideoDownloader là gì?', 'VideoDownloader คืออะไร?', 'VideoDownloader とは？', 'VideoDownloader란?', 'VideoDownloader 是什么？'),
    '最新版本': values('Latest release', 'Versi terbaru', 'Phiên bản mới nhất', 'รุ่นล่าสุด', '最新バージョン', '최신 버전', '最新版本'),
    '發行方式': values('Editions', 'Pilihan versi', 'Hình thức phát hành', 'รูปแบบการเผยแพร่', '配布形式', '배포 방식', '发行方式'),
    '作業系統': values('Operating system', 'Sistem operasi', 'Hệ điều hành', 'ระบบปฏิบัติการ', '対応 OS', '운영 체제', '操作系统'),
    '價格': values('Price', 'Harga', 'Giá', 'ราคา', '価格', '가격', '价格'),
    '免費，無廣告': values('Free, no ads', 'Gratis, tanpa iklan', 'Miễn phí, không quảng cáo', 'ฟรี ไม่มีโฆษณา', '無料・広告なし', '무료, 광고 없음', '免费，无广告'),
    '授權': values('License', 'Lisensi', 'Giấy phép', 'สัญญาอนุญาต', 'ライセンス', '라이선스', '许可'),
    '影片格式': values('Video formats', 'Format video', 'Định dạng video', 'รูปแบบวิดีโอ', '動画形式', '동영상 형식', '视频格式'),
    '音訊格式': values('Audio formats', 'Format audio', 'Định dạng âm thanh', 'รูปแบบเสียง', '音声形式', '오디오 형식', '音频格式'),
    '下載核心': values('Download engine', 'Mesin unduhan', 'Bộ tải xuống', 'ระบบดาวน์โหลด', 'ダウンロードエンジン', '다운로드 엔진', '下载核心'),
    '開發者': values('Developer', 'Pengembang', 'Nhà phát triển', 'ผู้พัฒนา', '開発者', '개발자', '开发者'),
    '如何用 VideoDownloader 下載影片？': values('How do I download a video?', 'Bagaimana cara mengunduh video?', 'Làm cách nào để tải video?', 'ดาวน์โหลดวิดีโออย่างไร?', '動画をダウンロードするには？', '동영상을 다운로드하는 방법', '如何用 VideoDownloader 下载视频？'),
    '四個步驟，從安裝到完成下載。': values('Four steps from setup to a completed download.', 'Empat langkah dari pemasangan hingga unduhan selesai.', 'Bốn bước từ cài đặt đến khi tải xong.', 'สี่ขั้นตอนตั้งแต่ติดตั้งจนดาวน์โหลดเสร็จ', 'インストールから完了までの4ステップ。', '설치부터 완료까지 네 단계입니다.', '四个步骤，从安装到完成下载。'),
    '下載程式': values('Get the app', 'Unduh aplikasi', 'Tải ứng dụng', 'ดาวน์โหลดแอป', 'アプリを入手', '앱 다운로드', '下载程序'),
    '貼上影片網址': values('Paste the video URL', 'Tempel URL video', 'Dán URL video', 'วาง URL วิดีโอ', '動画 URL を貼り付ける', '동영상 URL 붙여넣기', '粘贴视频网址'),
    '選擇格式與品質': values('Choose format and quality', 'Pilih format dan kualitas', 'Chọn định dạng và chất lượng', 'เลือกรูปแบบและคุณภาพ', '形式と品質を選択', '형식과 품질 선택', '选择格式与质量'),
    '開始下載': values('Start downloading', 'Mulai mengunduh', 'Bắt đầu tải xuống', 'เริ่มดาวน์โหลด', 'ダウンロード開始', '다운로드 시작', '开始下载'),
    '安裝版': values('Installer', 'Versi instalasi', 'Bản cài đặt', 'รุ่นติดตั้ง', 'インストーラー版', '설치 버전', '安装版'),
    '推薦': values('Recommended', 'Disarankan', 'Khuyên dùng', 'แนะนำ', 'おすすめ', '추천', '推荐'),
    '免安裝版': values('Portable app', 'Versi portabel', 'Bản di động', 'รุ่นพกพา', 'ポータブル版', '포터블 버전', '免安装版'),
    '系統需求': values('System requirements', 'Persyaratan sistem', 'Yêu cầu hệ thống', 'ความต้องการของระบบ', '動作環境', '시스템 요구 사항', '系统要求'),
    '更新內容': values('What’s new', 'Yang baru', 'Nội dung cập nhật', 'มีอะไรใหม่', '更新内容', '업데이트 내용', '更新内容'),
    '常見問題': values('Frequently asked questions', 'Pertanyaan umum', 'Câu hỏi thường gặp', 'คำถามที่พบบ่อย', 'よくある質問', '자주 묻는 질문', '常见问题'),
    '下載前想了解更多？先看看幾個常見問題。': values('Want to know more before downloading? Start with these common questions.', 'Ingin tahu lebih lanjut sebelum mengunduh? Lihat pertanyaan umum berikut.', 'Muốn tìm hiểu thêm trước khi tải? Hãy xem các câu hỏi thường gặp.', 'อยากทราบข้อมูลก่อนดาวน์โหลด? ดูคำถามที่พบบ่อยเหล่านี้', 'ダウンロード前に、よくある質問をご確認ください。', '다운로드 전에 자주 묻는 질문을 확인하세요.', '下载前想了解更多？先看看几个常见问题。'),
    '專案連結': values('Project links', 'Tautan proyek', 'Liên kết dự án', 'ลิงก์โครงการ', 'プロジェクトリンク', '프로젝트 링크', '项目链接'),
    '使用說明': values('Documentation', 'Petunjuk penggunaan', 'Hướng dẫn sử dụng', 'คู่มือการใช้งาน', '使い方', '사용 안내', '使用说明'),
    'MIT 授權': values('MIT License', 'Lisensi MIT', 'Giấy phép MIT', 'สัญญาอนุญาต MIT', 'MIT ライセンス', 'MIT 라이선스', 'MIT 许可')
  };
  const originals = new WeakMap();
  const originalTitle = document.title;
  const normalize = tag => {
    const value = String(tag || '').toLowerCase();
    if (value.startsWith('zh-hant') || value.startsWith('zh-tw') || value.startsWith('zh-hk') || value.startsWith('zh-mo')) return 'zh-TW';
    if (value.startsWith('zh')) return 'zh-CN';
    return languages.some(([code]) => value === code || value.startsWith(code + '-')) ? languages.find(([code]) => value === code || value.startsWith(code + '-'))[0] : 'en';
  };
  const translate = (source, code) => code === 'zh-TW' ? source : (messages[source] && messages[source][code]) || source;
  const apply = code => {
    document.documentElement.lang = code;
    document.querySelectorAll('body *:not(script):not(style):not(select)').forEach(element => {
      element.childNodes.forEach(node => {
        if (node.nodeType !== Node.TEXT_NODE || !node.nodeValue.trim()) return;
        if (!originals.has(node)) originals.set(node, node.nodeValue);
        const original = originals.get(node), trimmed = original.trim(), localized = translate(trimmed, code);
        node.nodeValue = original.replace(trimmed, localized);
      });
      ['aria-label', 'title', 'alt'].forEach(attribute => {
        if (!element.hasAttribute(attribute)) return;
        const dataName = 'i18n' + attribute.replace('-', '');
        if (!element.dataset[dataName]) element.dataset[dataName] = element.getAttribute(attribute);
        element.setAttribute(attribute, translate(element.dataset[dataName], code));
      });
    });
    const title = { en: 'VideoDownloader — Free video and audio downloader for Windows', id: 'VideoDownloader — Pengunduh video dan audio gratis untuk Windows', vi: 'VideoDownloader — Trình tải video và âm thanh miễn phí cho Windows', th: 'VideoDownloader — เครื่องมือดาวน์โหลดวิดีโอและเสียงฟรีสำหรับ Windows', ja: 'VideoDownloader — Windows用の無料動画・音声ダウンローダー', ko: 'VideoDownloader — Windows용 무료 동영상·오디오 다운로더', 'zh-CN': 'VideoDownloader — 免费 Windows 视频与音频下载工具' };
    document.title = code === 'zh-TW' ? originalTitle : title[code];
    select.value = code;
  };
  const select = document.getElementById('language-select');
  languages.forEach(([code, name]) => select.add(new Option(name, code)));
  let code;
  try { code = localStorage.getItem('videodownloader-language'); } catch (_) {}
  code = languages.some(([item]) => item === code) ? code : normalize(navigator.languages?.[0] || navigator.language);
  select.addEventListener('change', () => { code = select.value; try { localStorage.setItem('videodownloader-language', code); } catch (_) {} apply(code); });
  apply(code);
})();
