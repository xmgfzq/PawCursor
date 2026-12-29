using System;
using System.Globalization;

sealed class Locale
{
    public static readonly string[] NativeNames = { "简体中文", "繁體中文", "English", "日本語", "한국어" };

    public string TrayText;
    public string StudioTitle, StageTitle, HotkeyHint;
    public string TabLook, TabCursor, TabActions, TabSettings, TabInteract, TabWardrobe;
    public string WardrobeSection, WardrobeNote, WardrobeOnlyHuang, WardrobeTie, WardrobeScarf, WardrobeHat;
    public string WardrobeTieTip, WardrobeScarfTip, WardrobeHatTip, WardrobeCurrent, WardrobeNone, WardrobeClear, WardrobeHint;
    public string CompanionSection, ModePlay, ModeSmart, ModePark;
    public string ModePlayShort, ModeSmartShort, ModeParkShort;
    public string ModePlayTip, ModeSmartTip, ModeParkTip;
    public string FollowSpace, PositionLabel, PinShort, PinLater;
    public string ReduceLabel, FullscreenLabel, PauseKeyLabel, SoundGeneral, FocusSection, PrivacySection;
    public string[] Distances, Corners, PauseKeys;
    public string CoatSection, RandomCoat, SizeSection, VolumeSection, YarnLabel, CaptureHideLabel, OutlineLabel, LanguageSection;
    public string AutoStartLabel, AutoStartFailed;
    public string UpdateCheck, UpdateAvailable, UpdateChecking, UpdateDownloading, UpdateApplying, UpdateLatest, UpdateCheckFailed, UpdateDownloadFailed, UpdateWriteFailed;
    public string CursorSection, CursorSafeNote, CursorImport, LaserTrailLabel, ToyReactionLabel, CursorDialogTitle;
    public string Pause, Resume, Quit, Mute, Timeout, RunningNote, PausedNote;
    public string[] Coats, Cursors, Sizes, StudioActions, QuickChips, MoreActions, BaseActions, ActionHints;
    public string MoreEffects, ActionFootnote;

    static readonly Locale[] All =
    {
        // 0: Simplified Chinese (zh-CN)
        new Locale
        {
            TrayText = "PawCursor · Alt+P 或单击打开面板，双击退出",
            StudioTitle = "PawCursor Studio",
            StageTitle = "实时互动舞台",
            HotkeyHint = "按 Alt+P 随时打开/隐藏面板；关闭窗口仅隐藏，小猫继续在桌面陪伴。",
            TabLook = "外观花色",
            TabCursor = "鼠标指针",
            TabActions = "动作预览",
            TabSettings = "音效设置",
            TabInteract = "互动设置",
            TabWardrobe = "小衣橱",
            CompanionSection = "陪伴方式",
            ModePlay = "贴身互动", ModeSmart = "智能陪伴", ModePark = "靠边休息",
            ModePlayShort = "贴身", ModeSmartShort = "智能", ModeParkShort = "靠边",
            ModePlayTip = "紧跟鼠标，拖选时跳开推毛线",
            ModeSmartTip = "保持距离；松手拍爪，滚动一圈",
            ModeParkTip = "留在选定位置，偶尔眨眼、打盹",
            FollowSpace = "跟随距离", PositionLabel = "固定位置",
            PinShort = "或按 F2 取点", PinLater = "3 秒后取点",
            ReduceLabel = "减少动作", FullscreenLabel = "全屏收起", PauseKeyLabel = "暂停键", SoundGeneral = "声音与界面", FocusSection = "行为与隐私", PrivacySection = "隐私与启动",
            CoatSection = "选择花色",
            RandomCoat = "随机换一只",
            SizeSection = "猫咪体型",
            CursorSection = "逗猫鼠标指针",
            CursorSafeNote = "退出自动恢复默认",
            CursorImport = "导入图片…",
            LaserTrailLabel = "激光红点尾迹",
            ToyReactionLabel = "猫咪玩具联动",
            CursorDialogTitle = "选择自定义鼠标指针 (.cur / .ico / .png)",
            VolumeSection = "音效音量",
            YarnLabel = "拖动毛线球",
            CaptureHideLabel = "截图 / 录屏隐藏",
            AutoStartLabel = "开机自动启动",
            AutoStartFailed = "无法更新开机启动项，请检查当前用户的启动权限后重试。",
            WardrobeSection = "黄五一 · 小衣橱", WardrobeNote = "小领带与小围巾不能同时佩戴；圣诞帽可以自由搭配。", WardrobeOnlyHuang = "小衣橱目前只给黄五一使用；切回黄五一即可穿戴。",
            WardrobeTie = "小领带", WardrobeScarf = "小围巾", WardrobeHat = "圣诞帽",
            WardrobeTieTip = "红绿菱格领带 + 荷叶边小披肩", WardrobeScarfTip = "红色粗针织围巾 + 长尾", WardrobeHatTip = "红帽 + 白绒帽檐 + 白绒球",
            WardrobeCurrent = "当前搭配", WardrobeNone = "未佩戴饰品", WardrobeClear = "全部取下", WardrobeHint = "点击卡片穿戴 / 取下；左侧舞台和桌面上的黄五一同步预览。",
            UpdateCheck = "检查更新", UpdateAvailable = "发现 v{0} · 更新", UpdateChecking = "正在检查…", UpdateDownloading = "正在下载 v{0}…", UpdateApplying = "正在重启更新…", UpdateLatest = "已是最新", UpdateCheckFailed = "检查更新失败", UpdateDownloadFailed = "更新失败", UpdateWriteFailed = "无法写入原程序位置，已从临时目录启动新版；请手动把 PawCursor.exe 复制回原目录。",
            OutlineLabel = "描边",
            LanguageSection = "界面语言",
            Pause = "暂停跟随",
            Resume = "继续跟随",
            Quit = "退出 PawCursor",
            Mute = "静音",
            Timeout = "启动超时",
            RunningNote = "正在桌面陪伴中",
            PausedNote = "已暂停桌面跟随",
            Coats = new[] { "黑猫", "橘猫", "白猫·灰心", "三花", "美短银虎", "狸花", "暹罗猫", "奶牛猫", "布偶猫", "英短蓝猫", "金渐层", "银渐层", "德文·纯黑", "德文·左眼罩", "黄五一" },
            Cursors = new[] { "系统默认", "激光红点", "小鱼干", "毛线球", "逗猫羽毛", "小老鼠", "自定义指针" },
            Sizes = new[] { "小号", "中号", "大号" },
            Distances = new[] { "近一点", "适中", "多留空间" },
            Corners = new[] { "左上", "右上", "左下", "右下", "自由定位" },
            PauseKeys = new[] { "关闭", "Alt+Shift+P", "Ctrl+Alt+P" },
            StudioActions = new[] { "洗脸", "踩奶", "飞扑跳跃", "喵一声", "左爪拍击", "右爪拍击", "双爪拍击", "团身翻滚", "开心转圈", "转晕跌倒", "睡觉打盹", "伸懒腰醒来" },
            QuickChips = new[] { "洗脸", "踩奶", "三连拍" },
            MoreEffects = "更多效果",
            MoreActions = new[] { "抚摸呼噜", "受惊小跳", "挠耳朵", "抓蝴蝶", "抱毛线球", "忙碌转圈" },
            BaseActions = new[] { "待机", "坐下", "趴下" },
            ActionHints = new[] {
                "坐着休息时随机", "坐着休息时随机", "甩远停住 / 自动扑", "音量键 / 音量档位",
                "左键单击", "右键单击", "左右键同按", "鼠标滚轮",
                "来回甩约 3 次", "贴近绕三圈 / 猛甩 4 下", "静止约 10 秒", "移动 / 点击",
                "慢慢来回抚摸", "快速冲向休息的猫", "坐着休息时随机", "坐着休息时随机",
                "按住左键拖动", "系统忙时自动", "默认 / 光标停下", "光标停下约 1.5 秒", "坐久 / 静止更久"
            },
            ActionFootnote = "按钮同时驱动桌面猫（暂停仅舞台）；点击舞台＝左爪预览。移动鼠标跟随/小跑；隐藏光标跑开、恢复后跑回。飞扑按钮原地，甩远停住才真扑；途中点一下落地补拍；贴近绕猫三圈会转晕。",
        },
        // 1: Traditional Chinese (zh-TW)
        new Locale
        {
            TrayText = "PawCursor · Alt+P 或單擊打開面板，雙擊退出",
            StudioTitle = "PawCursor Studio",
            StageTitle = "即時互動舞台",
            HotkeyHint = "按 Alt+P 隨時打開/隱藏面板；關閉視窗僅隱藏，小貓繼續陪伴桌面。",
            TabLook = "外觀花色",
            TabCursor = "滑鼠指標",
            TabActions = "動作預覽",
            TabSettings = "音效設定",
            TabInteract = "互動設定",
            TabWardrobe = "小衣櫥",
            CompanionSection = "陪伴方式",
            ModePlay = "貼身互動", ModeSmart = "智慧陪伴", ModePark = "靠邊休息",
            ModePlayShort = "貼身", ModeSmartShort = "智慧", ModeParkShort = "靠邊",
            ModePlayTip = "緊跟滑鼠，拖選時跳開推毛線",
            ModeSmartTip = "保持距離；鬆手拍爪，捲動一圈",
            ModeParkTip = "留在選定位置，偶爾眨眼、打盹",
            FollowSpace = "跟隨距離", PositionLabel = "固定位置",
            PinShort = "或按 F2 取點", PinLater = "3 秒後取點",
            ReduceLabel = "減少動作", FullscreenLabel = "全螢幕收起", PauseKeyLabel = "暫停鍵", SoundGeneral = "聲音與介面", FocusSection = "行為與隱私", PrivacySection = "隱私與啟動",
            CoatSection = "選擇花色",
            RandomCoat = "隨機換一隻",
            SizeSection = "貓咪體型",
            CursorSection = "逗貓滑鼠指標",
            CursorSafeNote = "退出自動還原預設",
            CursorImport = "匯入圖片…",
            LaserTrailLabel = "雷射紅點尾跡",
            ToyReactionLabel = "貓咪玩具聯動",
            CursorDialogTitle = "選擇自訂滑鼠指標 (.cur / .ico / .png)",
            VolumeSection = "音效音量",
            YarnLabel = "拖動毛線球",
            CaptureHideLabel = "截圖 / 錄影隱藏",
            AutoStartLabel = "開機自動啟動",
            AutoStartFailed = "無法更新開機啟動項，請檢查目前使用者的啟動權限後重試。",
            WardrobeSection = "黃五一 · 小衣櫥", WardrobeNote = "小領帶與小圍巾不能同時佩戴；聖誕帽可以自由搭配。", WardrobeOnlyHuang = "小衣櫥目前只給黃五一使用；切回黃五一即可穿戴。",
            WardrobeTie = "小領帶", WardrobeScarf = "小圍巾", WardrobeHat = "聖誕帽",
            WardrobeTieTip = "紅綠菱格領帶 + 荷葉邊小披肩", WardrobeScarfTip = "紅色粗針織圍巾 + 長尾", WardrobeHatTip = "紅帽 + 白絨帽簷 + 白絨球",
            WardrobeCurrent = "目前搭配", WardrobeNone = "未佩戴飾品", WardrobeClear = "全部取下", WardrobeHint = "點擊卡片穿戴 / 取下；左側舞台與桌面上的黃五一同步預覽。",
            UpdateCheck = "檢查更新", UpdateAvailable = "發現 v{0} · 更新", UpdateChecking = "正在檢查…", UpdateDownloading = "正在下載 v{0}…", UpdateApplying = "正在重新啟動更新…", UpdateLatest = "已是最新", UpdateCheckFailed = "檢查更新失敗", UpdateDownloadFailed = "更新失敗", UpdateWriteFailed = "無法寫入原程式位置，已從暫存目錄啟動新版；請手動把 PawCursor.exe 複製回原目錄。",
            OutlineLabel = "描邊",
            LanguageSection = "介面語言",
            Pause = "暫停跟隨",
            Resume = "繼續跟隨",
            Quit = "退出 PawCursor",
            Mute = "靜音",
            Timeout = "啟動逾時",
            RunningNote = "正在桌面陪伴中",
            PausedNote = "已暫停桌面跟隨",
            Coats = new[] { "黑貓", "橘貓", "白貓·灰心", "三花", "美短銀虎", "狸花", "暹羅貓", "乳牛貓", "布偶貓", "英短藍貓", "金漸層", "銀漸層", "德文·純黑", "德文·左眼罩", "黃五一" },
            Cursors = new[] { "系統預設", "雷射紅點", "小魚乾", "毛線球", "逗貓羽毛", "小老鼠", "自訂指標" },
            Sizes = new[] { "小號", "中號", "大號" },
            Distances = new[] { "近一點", "適中", "多留空間" },
            Corners = new[] { "左上", "右上", "左下", "右下", "自由定位" },
            PauseKeys = new[] { "關閉", "Alt+Shift+P", "Ctrl+Alt+P" },
            StudioActions = new[] { "洗臉", "踩奶", "飛撲跳躍", "喵一聲", "左爪拍擊", "右爪拍擊", "雙爪拍擊", "團身翻滾", "開心轉圈", "轉暈跌倒", "睡覺打盹", "伸懶腰醒來" },
            QuickChips = new[] { "洗臉", "踩奶", "三連拍" },
            MoreEffects = "更多效果",
            MoreActions = new[] { "撫摸呼嚕", "受驚小跳", "撓耳朵", "抓蝴蝶", "抱毛線球", "忙碌轉圈" },
            BaseActions = new[] { "待機", "坐下", "趴下" },
            ActionHints = new[] {
                "坐著休息時隨機", "坐著休息時隨機", "甩遠停住 / 自動撲", "音量鍵 / 音量檔位",
                "左鍵單擊", "右鍵單擊", "左右鍵同按", "滑鼠滾輪",
                "來回甩約 3 次", "貼近繞三圈 / 猛甩 4 下", "靜止約 10 秒", "移動 / 點擊",
                "慢慢來回撫摸", "快速衝向休息的貓", "坐著休息時隨機", "坐著休息時隨機",
                "按住左鍵拖動", "系統忙時自動", "預設 / 游標停下", "游標停下約 1.5 秒", "坐久 / 靜止更久"
            },
            ActionFootnote = "按鈕同時驅動桌面貓（暫停僅舞台）；點擊舞台＝左爪預覽。移動滑鼠跟隨/小跑；隱藏游標跑開、恢復後跑回。飛撲按鈕原地，甩遠停住才真撲；途中點一下落地補拍；貼近繞貓三圈會轉暈。",
        },
        // 2: English (en)
        new Locale
        {
            TrayText = "PawCursor · Alt+P or click studio, double-click quit",
            StudioTitle = "PawCursor Studio",
            StageTitle = "Live Stage",
            HotkeyHint = "Press Alt+P anytime to toggle this window. Closing hides it while your kitten stays active.",
            TabLook = "Coats",
            TabCursor = "Cursor",
            TabActions = "Actions",
            TabSettings = "Settings",
            TabInteract = "Interact",
            TabWardrobe = "Wardrobe",
            CompanionSection = "Companion mode",
            ModePlay = "Playful", ModeSmart = "Smart", ModePark = "Rest in place",
            ModePlayShort = "Playful", ModeSmartShort = "Smart", ModeParkShort = "Rest",
            ModePlayTip = "Follow closely; hop aside while dragging",
            ModeSmartTip = "Keep distance; release to swat, one roll",
            ModeParkTip = "Stay put, blink and nap",
            FollowSpace = "Following distance", PositionLabel = "Fixed position",
            PinShort = "or press F2", PinLater = "Pin in 3s",
            ReduceLabel = "Less motion", FullscreenLabel = "Full screen", PauseKeyLabel = "Pause key", SoundGeneral = "Sound & interface", FocusSection = "Behavior & privacy", PrivacySection = "Privacy & startup",
            CoatSection = "Choose Coat",
            RandomCoat = "Surprise Me",
            SizeSection = "Kitten Size",
            CursorSection = "Toy Pointer",
            CursorSafeNote = "Auto-restores on exit",
            CursorImport = "Import…",
            LaserTrailLabel = "Laser Trail",
            ToyReactionLabel = "Cat Toy React",
            CursorDialogTitle = "Choose Custom Cursor (.cur / .ico / .png)",
            VolumeSection = "Sound Volume",
            YarnLabel = "Yarn on drag",
            CaptureHideLabel = "Hide in captures",
            AutoStartLabel = "Launch at startup",
            AutoStartFailed = "Couldn't update the Windows startup entry. Check your startup permissions and try again.",
            WardrobeSection = "Huang Wuyi · Wardrobe", WardrobeNote = "Tie and scarf can't be worn together; the Santa hat can pair with either.", WardrobeOnlyHuang = "This wardrobe is for Huang Wuyi only; switch back to Huang Wuyi to wear these.",
            WardrobeTie = "Little tie", WardrobeScarf = "Little scarf", WardrobeHat = "Santa hat",
            WardrobeTieTip = "Argyle tie & ruffled cape", WardrobeScarfTip = "Red knit scarf & long tail", WardrobeHatTip = "Red hat, white fur & pom",
            WardrobeCurrent = "Current look", WardrobeNone = "No accessories", WardrobeClear = "Clear all", WardrobeHint = "Click a card to wear or remove it; the stage and desktop Huang Wuyi preview live.",
            UpdateCheck = "Check updates", UpdateAvailable = "v{0} available · Update", UpdateChecking = "Checking…", UpdateDownloading = "Downloading v{0}…", UpdateApplying = "Restarting to update…", UpdateLatest = "Up to date", UpdateCheckFailed = "Update check failed", UpdateDownloadFailed = "Update failed", UpdateWriteFailed = "Could not write the original program folder. The new version was started from the temporary folder; copy PawCursor.exe back manually.",
            OutlineLabel = "Outline",
            LanguageSection = "Interface Language",
            Pause = "Pause",
            Resume = "Resume",
            Quit = "Quit PawCursor",
            Mute = "Mute",
            Timeout = "Startup timed out",
            RunningNote = "Active on desktop",
            PausedNote = "Paused on desktop",
            Coats = new[] { "Black Cat", "Orange", "White Heart", "Calico", "Silver Tabby", "Mackerel", "Siamese", "Tuxedo", "Ragdoll", "British Blue", "Golden", "Silver Mist", "Devon Black", "Devon Mask", "Huang Wuyi" },
            Cursors = new[] { "System Default", "Laser Dot", "Dried Fish", "Yarn Ball", "Feather Toy", "Toy Mouse", "Custom Image" },
            Sizes = new[] { "Small", "Medium", "Large" },
            Distances = new[] { "Close", "Medium", "Extra space" },
            Corners = new[] { "Top-L", "Top-R", "Bot-L", "Bot-R", "Free" },
            PauseKeys = new[] { "Off", "Alt+Shift+P", "Ctrl+Alt+P" },
            StudioActions = new[] { "Wash Face", "Knead", "Pounce Leap", "Meow", "Left Swat", "Right Swat", "Both Swat", "Roll Over", "Happy Spin", "Dizzy Fall", "Take a Nap", "Stretch Wake" },
            QuickChips = new[] { "Wash", "Knead", "3 Swats" },
            MoreEffects = "More effects",
            MoreActions = new[] { "Pet Purr", "Startle Hop", "Ear Scratch", "Catch Butterfly", "Hold Yarn", "Busy Spinner" },
            BaseActions = new[] { "Idle", "Sit", "Lie Down" },
            ActionHints = new[] {
                "Idle random", "Idle random", "Flick & stop / auto", "Volume keys",
                "Left click", "Right click", "Both click", "Mouse wheel",
                "Shake ~3x", "Close 3 laps / shake 4x", "Idle ~10s", "Move / click",
                "Slow stroke", "Fast dash", "Idle random", "Idle random",
                "Hold + drag", "OS busy", "Default / stop", "Stop ~1.5s", "Rest longer"
            },
            ActionFootnote = "Buttons also drive the desktop cat (paused = stage only); stage click = left-swat preview. Move to follow/trot; hidden cursor runs away and returns. Pounce here is in place; flick-and-stop pounces for real; click mid-pounce for a landing swat; circle close around the cat three times to make it dizzy.",
        },
        // 3: Japanese (ja)
        new Locale
        {
            TrayText = "PawCursor · Alt+P/クリックで設定、ダブルクリック終了",
            StudioTitle = "PawCursor Studio",
            StageTitle = "ライブステージ",
            HotkeyHint = "Alt+P でいつでも開閉できます。閉じても子猫はデスクトップに残ります。",
            TabLook = "毛色",
            TabCursor = "ポインタ",
            TabActions = "アクション",
            TabSettings = "設定",
            TabInteract = "ふれあい",
            TabWardrobe = "衣装",
            CompanionSection = "モード",
            ModePlay = "いっしょに遊ぶ", ModeSmart = "おまかせ", ModePark = "指定位置で休む",
            ModePlayShort = "いっしょ", ModeSmartShort = "おまかせ", ModeParkShort = "休む",
            ModePlayTip = "近くについて、ドラッグで離れて押す",
            ModeSmartTip = "距離を保ち、離すとパンチ、1回転",
            ModeParkTip = "指定位置でまばたきやお昼寝",
            FollowSpace = "ついてくる距離", PositionLabel = "固定位置",
            PinShort = "F2 でも可", PinLater = "3 秒後に固定",
            ReduceLabel = "動きを減らす", FullscreenLabel = "全画面で隠す", PauseKeyLabel = "一時停止キー", SoundGeneral = "サウンドと表示", FocusSection = "行動とプライバシー", PrivacySection = "プライバシーと起動",
            CoatSection = "毛色を選ぶ",
            RandomCoat = "ランダム",
            SizeSection = "サイズ",
            CursorSection = "おもちゃポインタ",
            CursorSafeNote = "終了時に自動復元",
            CursorImport = "画像を選択…",
            LaserTrailLabel = "レーザー軌跡",
            ToyReactionLabel = "猫の反応連動",
            CursorDialogTitle = "カスタムポインタを選択 (.cur / .ico / .png)",
            VolumeSection = "効果音の音量",
            YarnLabel = "毛糸玉",
            CaptureHideLabel = "スクショ・録画で隠す",
            AutoStartLabel = "起動時に自動起動",
            AutoStartFailed = "スタートアップ項目を更新できませんでした。権限を確認して再試行してください。",
            WardrobeSection = "黄五一 · 衣装", WardrobeNote = "ネクタイとマフラーは同時に付けられません。サンタ帽は自由に組み合わせられます。", WardrobeOnlyHuang = "この衣装は黄五一専用です。黄五一に戻ると着けられます。",
            WardrobeTie = "小さなネクタイ", WardrobeScarf = "小さなマフラー", WardrobeHat = "サンタ帽",
            WardrobeTieTip = "アーガイル柄ネクタイ + フリルケープ", WardrobeScarfTip = "赤いニットマフラー + 長い房", WardrobeHatTip = "赤い帽子・白ファー・白ポンポン",
            WardrobeCurrent = "現在のコーデ", WardrobeNone = "アクセサリーなし", WardrobeClear = "すべて外す", WardrobeHint = "カードを押して着脱。左のステージとデスクトップの黄五一にすぐ反映されます。",
            UpdateCheck = "更新確認", UpdateAvailable = "v{0} あり · 更新", UpdateChecking = "確認中…", UpdateDownloading = "v{0} をダウンロード中…", UpdateApplying = "再起動して更新中…", UpdateLatest = "最新です", UpdateCheckFailed = "更新確認に失敗", UpdateDownloadFailed = "更新失敗", UpdateWriteFailed = "元の場所に書き込めませんでした。一時フォルダーから新版を起動しました。PawCursor.exe を元のフォルダーへ手動でコピーしてください。",
            OutlineLabel = "アウトライン",
            LanguageSection = "表示言語",
            Pause = "一時停止",
            Resume = "再開",
            Quit = "終了する",
            Mute = "ミュート",
            Timeout = "起動がタイムアウトしました",
            RunningNote = "デスクトップで稼働中",
            PausedNote = "一時停止中",
            Coats = new[] { "黒猫", "茶トラ", "白猫ハート", "三毛猫", "アメショ", "キジトラ", "シャム猫", "ハチワレ", "ラグドール", "ブリブルー", "金シェード", "銀シェード", "デボン黒", "デボン左仮面", "黄五一" },
            Cursors = new[] { "システム標準", "レーザー赤点", "煮干し", "毛糸玉", "猫じゃらし", "ネズミ玩具", "カスタム画像" },
            Sizes = new[] { "小", "中", "大" },
            Distances = new[] { "近め", "ふつう", "広め" },
            Corners = new[] { "左上", "右上", "左下", "右下", "自由配置" },
            PauseKeys = new[] { "オフ", "Alt+Shift+P", "Ctrl+Alt+P" },
            StudioActions = new[] { "顔洗い", "ふみふみ", "飛びつき", "にゃー", "左パンチ", "右パンチ", "両手パンチ", "ごろりん", "ハッピー回転", "めまい転び", "おやすみ", "のび〜起床" },
            QuickChips = new[] { "顔洗い", "ふみ", "3連打" },
            MoreEffects = "その他の効果",
            MoreActions = new[] { "なでなで", "びっくり小跳", "耳をかく", "蝶々キャッチ", "毛糸だっこ", "忙しいくるくる" },
            BaseActions = new[] { "待機", "おすわり", "ふせ" },
            ActionHints = new[] {
                "座って休むとランダム", "座って休むとランダム", "振って止まる / 自動", "音量キー / 音量設定",
                "左クリック", "右クリック", "左右同時押し", "マウスホイール",
                "往復3回ほど", "近くを3周 / 強く4回", "約10秒静止", "移動 / クリック",
                "ゆっくり撫でる", "速く近づく", "座って休むとランダム", "座って休むとランダム",
                "左ドラッグで保持", "OSビジー時", "デフォルト / 停止", "止まって約1.5秒", "長く休むと"
            },
            ActionFootnote = "ボタンはデスクトップの猫も動かします（一時停止中は舞台のみ）。舞台クリックは左パンチのプレビュー。マウス移動で追従、カーソル非表示で逃げて復帰。飛びつきは原地、振って止まると本物。途中クリックで着地パンチ、近くを3周すると目が回ります。",
        },
        // 4: Korean (ko)
        new Locale
        {
            TrayText = "PawCursor · Alt+P 또는 클릭 패널, 더블클릭 종료",
            StudioTitle = "PawCursor Studio",
            StageTitle = "실시간 무대",
            HotkeyHint = "Alt+P 로 언제든 패널을 열 수 있습니다. 창을 닫아도 고양이는 계속 함께합니다.",
            TabLook = "털색",
            TabCursor = "커서",
            TabActions = "동작",
            TabSettings = "설정",
            TabInteract = "교감",
            TabWardrobe = "옷장",
            CompanionSection = "동행 모드",
            ModePlay = "가까이 놀기", ModeSmart = "스마트", ModePark = "자리 고정",
            ModePlayShort = "가까이", ModeSmartShort = "스마트", ModeParkShort = "고정",
            ModePlayTip = "가까이 따라오고, 드래그 땐 떨어져 밀기",
            ModeSmartTip = "거리를 두고, 손을 떼면 앞발, 한 번",
            ModeParkTip = "고른 자리에서 눈을 깜빡이고 낮잠을 자요",
            FollowSpace = "따라오는 거리", PositionLabel = "고정 위치",
            PinShort = "F2로도 가능", PinLater = "3초 후 고정",
            ReduceLabel = "움직임 줄이기", FullscreenLabel = "전체 화면", PauseKeyLabel = "일시정지 키", SoundGeneral = "소리 및 화면", FocusSection = "행동 및 개인정보", PrivacySection = "개인정보 및 시작",
            CoatSection = "털 색상 선택",
            RandomCoat = "랜덤 뽑기",
            SizeSection = "고양이 크기",
            CursorSection = "장난감 커서",
            CursorSafeNote = "종료 시 자동 복원",
            CursorImport = "이미지 불러오기…",
            LaserTrailLabel = "레이저 잔상",
            ToyReactionLabel = "고양이 반응 연동",
            CursorDialogTitle = "사용자 지정 커서 선택 (.cur / .ico / .png)",
            VolumeSection = "효과음 음량",
            YarnLabel = "드래그 실타래",
            CaptureHideLabel = "캡처 시 숨기기",
            AutoStartLabel = "Windows 시작 시 실행",
            AutoStartFailed = "Windows 시작 항목을 업데이트하지 못했습니다. 시작 권한을 확인한 뒤 다시 시도하세요.",
            WardrobeSection = "황우이 · 옷장", WardrobeNote = "넥타이와 목도리는 함께 착용할 수 없고, 산타 모자는 자유롭게 함께 쓸 수 있어요.", WardrobeOnlyHuang = "이 옷장은 황우이 전용입니다. 황우이로 돌아오면 착용할 수 있어요.",
            WardrobeTie = "작은 넥타이", WardrobeScarf = "작은 목도리", WardrobeHat = "산타 모자",
            WardrobeTieTip = "아가일 넥타이 + 프릴 케이프", WardrobeScarfTip = "빨간 니트 목도리 + 긴 꼬리", WardrobeHatTip = "빨간 모자 + 흰 털 + 흰 방울",
            WardrobeCurrent = "현재 조합", WardrobeNone = "액세서리 없음", WardrobeClear = "모두 벗기", WardrobeHint = "카드를 눌러 착용/해제하세요. 왼쪽 무대와 바탕화면의 황우이에 바로 반영됩니다.",
            UpdateCheck = "업데이트 확인", UpdateAvailable = "v{0} 있음 · 업데이트", UpdateChecking = "확인 중…", UpdateDownloading = "v{0} 다운로드 중…", UpdateApplying = "다시 시작하여 업데이트…", UpdateLatest = "최신 버전", UpdateCheckFailed = "업데이트 확인 실패", UpdateDownloadFailed = "업데이트 실패", UpdateWriteFailed = "원래 위치에 쓸 수 없습니다. 임시 폴더에서 새 버전을 실행했습니다. PawCursor.exe를 원래 폴더로 직접 복사해 주세요.",
            OutlineLabel = "외곽선",
            LanguageSection = "인터페이스 언어",
            Pause = "일시정지",
            Resume = "다시 시작",
            Quit = "PawCursor 종료",
            Mute = "음소거",
            Timeout = "시작 시간 초과",
            RunningNote = "바탕화면에서 활동 중",
            PausedNote = "일시정지됨",
            Coats = new[] { "검은 냥이", "치즈 태비", "하트 백냥", "삼색 냥이", "실버 태비", "고등어냥", "샴 고양이", "턱시도냥", "랙돌", "블루 숏헤어", "골드 셰이드", "실버 셰이드", "데본 블랙", "데본 왼마스크", "황우이" },
            Cursors = new[] { "시스템 기본", "레이저 포인트", "말린 생선", "털실 공", "깃털 낚시대", "장난감 쥐", "사용자 이미지" },
            Sizes = new[] { "작게", "보통", "크게" },
            Distances = new[] { "가까이", "보통", "넉넉하게" },
            Corners = new[] { "왼위", "오른위", "왼아래", "오른아래", "자유" },
            PauseKeys = new[] { "끄기", "Alt+Shift+P", "Ctrl+Alt+P" },
            StudioActions = new[] { "세수하기", "꾹꾹이", "점프 덮치기", "야옹", "왼발 펀치", "오른발 펀치", "양발 펀치", "구르기", "신난 회전", "어질 꽈당", "낮잠 자기", "기지개 기상" },
            QuickChips = new[] { "세수", "꾹꾹이", "3연타" },
            MoreEffects = "더 많은 효과",
            MoreActions = new[] { "쓰담쓰담", "깜짝 점프", "귀 긁기", "나비 잡기", "털실 안기", "바쁜 빙글" },
            BaseActions = new[] { "대기", "앉기", "엎드리기" },
            ActionHints = new[] {
                "앉아 쉴 때 무작위", "앉아 쉴 때 무작위", "휙 멈추면 / 자동", "볼륨 키 / 설정",
                "왼쪽 클릭", "오른쪽 클릭", "좌우 동시 클릭", "마우스 휠",
                "3회 정도 흔들기", "가까이 3바퀴 / 세게 4회", "약 10초 정지", "이동 / 클릭",
                "천천히 쓰다듬기", "빠르게 다가가기", "앉아 쉴 때 무작위", "앉아 쉴 때 무작위",
                "왼쪽 드래그로 들기", "OS 사용 중", "기본 / 정지", "정지 후 1.5초", "오래 쉬면"
            },
            ActionFootnote = "버튼은 데스크톱 고양이도 움직입니다(일시정지 시 무대만). 무대 클릭은 왼발 미리보기. 마우스 이동 시 따라가고, 커서가 숨으면 도망갔다 돌아옵니다. 도약 버튼은 제자리, 휙 멈추면 진짜 도약. 도중 클릭하면 착지 후 앞발, 가까이 3바퀴 그리면 어질해요.",
        }
    };

    public static int Count { get { return All.Length; } }

    public static Locale Get(int id)
    {
        return All[id >= 0 && id < All.Length ? id : 0];
    }

    public static int Detect()
    {
        CultureInfo ui = CultureInfo.CurrentUICulture;
        string name = ui.Name;
        string two = ui.TwoLetterISOLanguageName;
        if (String.Equals(two, "zh", StringComparison.OrdinalIgnoreCase))
        {
            if (name.IndexOf("Hant", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("TW", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("HK", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("MO", StringComparison.OrdinalIgnoreCase) >= 0)
                return 1;
            return 0;
        }
        if (String.Equals(two, "ja", StringComparison.OrdinalIgnoreCase)) return 3;
        if (String.Equals(two, "ko", StringComparison.OrdinalIgnoreCase)) return 4;
        return 2;
    }

    public static void VerifyAll(int coatCount, int actionCount)
    {
        for (int i = 0; i < All.Length; i++)
        {
            Locale loc = All[i];
            if (String.IsNullOrEmpty(loc.TrayText) || loc.TrayText.Length > 63)
                throw new InvalidOperationException("Invalid tray text for locale " + i);
            if (loc.Coats == null || loc.Coats.Length != coatCount)
                throw new InvalidOperationException("Coat label mismatch for locale " + i);
            if (loc.Cursors == null || loc.Cursors.Length != CursorToys.Count)
                throw new InvalidOperationException("Cursor label mismatch for locale " + i);
            if (loc.StudioActions == null || loc.StudioActions.Length != actionCount)
                throw new InvalidOperationException("Studio action mismatch for locale " + i);
            if (loc.Sizes == null || loc.Sizes.Length != 3)
                throw new InvalidOperationException("Size label mismatch for locale " + i);
            if (String.IsNullOrEmpty(loc.AutoStartLabel) || String.IsNullOrEmpty(loc.AutoStartFailed) ||
            String.IsNullOrEmpty(loc.UpdateCheck) || String.IsNullOrEmpty(loc.UpdateAvailable) ||
            String.IsNullOrEmpty(loc.UpdateChecking) || String.IsNullOrEmpty(loc.UpdateDownloading) ||
            String.IsNullOrEmpty(loc.UpdateApplying) || String.IsNullOrEmpty(loc.UpdateLatest) ||
            String.IsNullOrEmpty(loc.UpdateCheckFailed) || String.IsNullOrEmpty(loc.UpdateDownloadFailed) ||
            String.IsNullOrEmpty(loc.UpdateWriteFailed) || String.IsNullOrEmpty(loc.TabWardrobe) || String.IsNullOrEmpty(loc.WardrobeSection) || String.IsNullOrEmpty(loc.WardrobeNote) || String.IsNullOrEmpty(loc.WardrobeOnlyHuang) || String.IsNullOrEmpty(loc.WardrobeTie) || String.IsNullOrEmpty(loc.WardrobeScarf) || String.IsNullOrEmpty(loc.WardrobeHat) || String.IsNullOrEmpty(loc.WardrobeTieTip) || String.IsNullOrEmpty(loc.WardrobeScarfTip) || String.IsNullOrEmpty(loc.WardrobeHatTip) || String.IsNullOrEmpty(loc.WardrobeCurrent) || String.IsNullOrEmpty(loc.WardrobeNone) || String.IsNullOrEmpty(loc.WardrobeClear) || String.IsNullOrEmpty(loc.WardrobeHint))
                throw new InvalidOperationException("Auto-start label missing for locale " + i);
            if (loc.MoreActions == null || loc.MoreActions.Length != 6 || loc.BaseActions == null || loc.BaseActions.Length != 3 ||
                loc.ActionHints == null || loc.ActionHints.Length != 21 || String.IsNullOrEmpty(loc.ActionFootnote))
                throw new InvalidOperationException("Action trigger labels missing for locale " + i);
            if (String.IsNullOrEmpty(loc.TabInteract) || String.IsNullOrEmpty(loc.CompanionSection) ||
                String.IsNullOrEmpty(loc.ModePlay) || String.IsNullOrEmpty(loc.ModeSmart) || String.IsNullOrEmpty(loc.ModePark) ||
                String.IsNullOrEmpty(loc.ModePlayTip) || String.IsNullOrEmpty(loc.ModeSmartTip) || String.IsNullOrEmpty(loc.ModeParkTip) ||
                String.IsNullOrEmpty(loc.ModePlayShort) || String.IsNullOrEmpty(loc.ModeSmartShort) || String.IsNullOrEmpty(loc.ModeParkShort) ||
                String.IsNullOrEmpty(loc.FollowSpace) || String.IsNullOrEmpty(loc.PositionLabel) ||
                String.IsNullOrEmpty(loc.PinShort) || String.IsNullOrEmpty(loc.PinLater) ||
                String.IsNullOrEmpty(loc.ReduceLabel) || String.IsNullOrEmpty(loc.FullscreenLabel) || String.IsNullOrEmpty(loc.PauseKeyLabel) ||
                String.IsNullOrEmpty(loc.SoundGeneral) || String.IsNullOrEmpty(loc.FocusSection) || String.IsNullOrEmpty(loc.PrivacySection))
                throw new InvalidOperationException("Companion labels missing for locale " + i);
            if (loc.Distances == null || loc.Distances.Length != 3 || loc.Corners == null || loc.Corners.Length != 5 ||
                loc.PauseKeys == null || loc.PauseKeys.Length != 3)
                throw new InvalidOperationException("Companion choice labels missing for locale " + i);
        }
    }
}
