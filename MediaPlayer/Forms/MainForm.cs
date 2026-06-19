using MediaPlayer.Controls;
using MediaPlayer.Models;
using MediaPlayer.Services;
using NAudio.Wave;
using System.Drawing.Drawing2D;

namespace MediaPlayer.Forms;

/// <summary>
/// 主窗体 - 媒体播放器主要界面
/// 涵盖课程知识点：WinForm窗体与控件、GDI+绘图、事件驱动编程、多媒体处理
/// </summary>
public partial class MainForm : Form
{
    // 服务层
    private readonly PlayerService _player;
    private readonly DatabaseService _db;

    // 当前播放列表
    private List<MediaItem> _playlist = new();
    private int _currentIndex = -1;

    // UI 控件
    private ModernTitleBar _titleBar = null!;
    private Panel _sidePanel = null!;       // 左侧专辑封面区域
    private Panel _mainPanel = null!;       // 右侧主区域
    private Panel _playlistPanel = null!;   // 播放列表面板

    private PictureBox _albumArt = null!;
    private Label _lblTitle = null!;
    private Label _lblArtist = null!;
    private Label _lblAlbum = null!;
    private Label _lblCurrentTime = null!;
    private Label _lblTotalTime = null!;
    private VisualizationControl _visualization = null!;

    // 自定义进度条
    private TrackBar _progressBar = null!;
    private TrackBar _volumeBar = null!;
    private Label _lblVolume = null!;

    // 播放控制按钮
    private Button _btnPrev = null!;
    private Button _btnPlayPause = null!;
    private Button _btnNext = null!;
    private Button _btnStop = null!;

    // 播放列表 ListView
    private ListView _listPlaylist = null!;
    private ContextMenuStrip _playlistMenu = null!;

    // 菜单
    private MenuStrip _menuStrip = null!;

    // 更新UI定时器
    private System.Windows.Forms.Timer _uiTimer = null!;

    // 主题色（参考 ReaLTaiizor Dungeon 暗色主题配色）
    private readonly Color _darkBg = Color.FromArgb(30, 30, 30);
    private readonly Color _panelBg = Color.FromArgb(38, 38, 38);
    private readonly Color _accentColor = Color.FromArgb(66, 133, 244);  // 谷歌蓝，更醒目
    private readonly Color _accentLight = Color.FromArgb(100, 160, 255);
    private readonly Color _fgColor = Color.FromArgb(230, 230, 230);
    private readonly Color _dimColor = Color.FromArgb(150, 150, 150);
    private readonly Color _borderColor = Color.FromArgb(60, 60, 60);
    private readonly Color _btnHover = Color.FromArgb(55, 55, 55);
    private readonly Color _btnPlayBg = Color.FromArgb(66, 133, 244);
    private readonly Color _btnPlayHover = Color.FromArgb(80, 150, 255);
    private readonly Color _highlightBlue = Color.FromArgb(66, 133, 244);

    // 播放模式
    private enum PlayMode { Normal, RepeatOne, Shuffle }
    private PlayMode _playMode = PlayMode.Normal;
    private Random _shuffleRandom = new();

    public MainForm()
    {
        _player = new PlayerService();
        _db = new DatabaseService();
        InitializeComponent();
        SetupEvents();
        LoadSavedPlaylist();
    }

    private void InitializeComponent()
    {
        // ─── 窗体设置 ─────────────────────────────────────
        this.Text = "媒体播放器";
        this.Size = new Size(1000, 680);
        this.MinimumSize = new Size(800, 550);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = _darkBg;
        this.ForeColor = _fgColor;
        this.FormBorderStyle = FormBorderStyle.None; // 自定义标题栏
        this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        // ─── 标题栏 ───────────────────────────────────────
        _titleBar = new ModernTitleBar
        {
            TitleText = "♪ 媒体播放器 — Windows程序设计期末项目"
        };

        // ─── 菜单栏 ───────────────────────────────────────
        _menuStrip = new MenuStrip
        {
            BackColor = _panelBg,
            ForeColor = _fgColor,
            Dock = DockStyle.Top,
            Padding = new Padding(4, 2, 0, 2)
        };

        var fileMenu = new ToolStripMenuItem("文件(&F)");
        fileMenu.DropDownItems.AddRange(new ToolStripItem[]
        {
            new ToolStripMenuItem("打开文件(&O)...", null, (_, _) => OpenFile(), Keys.Control | Keys.O),
            new ToolStripMenuItem("打开文件夹(&F)...", null, (_, _) => OpenFolder(), Keys.Control | Keys.F),
            new ToolStripSeparator(),
            new ToolStripMenuItem("保存播放列表(&S)", null, (_, _) => SavePlaylist(), Keys.Control | Keys.S),
            new ToolStripMenuItem("加载播放列表(&L)", null, (_, _) => LoadPlaylist(), Keys.Control | Keys.L),
            new ToolStripSeparator(),
            new ToolStripMenuItem("退出(&X)", null, (_, _) => Close())
        });

        var playMenu = new ToolStripMenuItem("播放(&P)");
        playMenu.DropDownItems.AddRange(new ToolStripItem[]
        {
            new ToolStripMenuItem("播放/暂停", null, (_, _) => TogglePlayPause()),
            new ToolStripMenuItem("下一曲", null, (_, _) => PlayNext()),
            new ToolStripMenuItem("上一曲", null, (_, _) => PlayPrevious()),
            new ToolStripSeparator(),
            new ToolStripMenuItem("顺序播放", null, (_, _) => _playMode = PlayMode.Normal) { Checked = true },
            new ToolStripMenuItem("单曲循环", null, (_, _) => _playMode = PlayMode.RepeatOne),
            new ToolStripMenuItem("随机播放", null, (_, _) => _playMode = PlayMode.Shuffle),
        });

        var helpMenu = new ToolStripMenuItem("帮助(&H)");
        helpMenu.DropDownItems.Add("关于(&A)...").Click += (_, _) =>
        {
            new AboutForm().ShowDialog(this);
        };

        _menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, playMenu, helpMenu });

        // ─── 左侧面板（专辑封面）─────────────────────────
        _sidePanel = new Panel
        {
            Location = new Point(0, _menuStrip.Height + _titleBar.Height),
            Size = new Size(280, 420),
            BackColor = _panelBg
        };

        _albumArt = new PictureBox
        {
            Location = new Point(20, 20),
            Size = new Size(240, 240),
            BackColor = Color.FromArgb(20, 20, 20),
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.None,
            Image = CreateDefaultAlbumArt()
        };

        // 专辑信息
        _lblTitle = new Label
        {
            Text = "未播放",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = _fgColor,
            Location = new Point(15, 270),
            Size = new Size(250, 30),
            TextAlign = ContentAlignment.MiddleCenter
        };
        _lblArtist = new Label
        {
            Text = "请打开音乐文件开始播放",
            Font = new Font("Segoe UI", 10f),
            ForeColor = _dimColor,
            Location = new Point(15, 300),
            Size = new Size(250, 20),
            TextAlign = ContentAlignment.MiddleCenter
        };
        _lblAlbum = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 9f),
            ForeColor = _dimColor,
            Location = new Point(15, 320),
            Size = new Size(250, 20),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _sidePanel.Controls.AddRange(new Control[] { _albumArt, _lblTitle, _lblArtist, _lblAlbum });

        // ─── 右侧主区域 ──────────────────────────────────
        _mainPanel = new Panel
        {
            Location = new Point(280, _menuStrip.Height + _titleBar.Height),
            Size = new Size(720, 420),
            BackColor = _darkBg
        };

        // 可视化控件
        _visualization = new VisualizationControl
        {
            Location = new Point(10, 10),
            Size = new Size(695, 120)
        };

        // 时间标签
        _lblCurrentTime = new Label
        {
            Text = "00:00",
            Font = new Font("Segoe UI", 9f),
            ForeColor = _dimColor,
            Location = new Point(10, 140),
            Size = new Size(50, 20)
        };
        _lblTotalTime = new Label
        {
            Text = "00:00",
            Font = new Font("Segoe UI", 9f),
            ForeColor = _dimColor,
            Location = new Point(655, 140),
            Size = new Size(50, 20),
            TextAlign = ContentAlignment.MiddleRight
        };

        // 进度条
        _progressBar = new TrackBar
        {
            Location = new Point(60, 138),
            Size = new Size(590, 30),
            Minimum = 0,
            Maximum = 1000,
            TickStyle = TickStyle.None,
            BackColor = _darkBg,
            ForeColor = _accentColor,
            Value = 0
        };

        // 控制按钮
        _btnPrev = CreateControlButton("⏮", 230, 175);
        _btnPlayPause = CreateControlButton("▶", 310, 165, new Size(65, 50));
        _btnStop = CreateControlButton("⏹", 395, 175);
        _btnNext = CreateControlButton("⏭", 465, 175);

        // 音量控制
        _lblVolume = new Label
        {
            Text = "🔊",
            Font = new Font("Segoe UI", 12f),
            ForeColor = _dimColor,
            Location = new Point(500, 183),
            Size = new Size(30, 20),
            TextAlign = ContentAlignment.MiddleLeft
        };
        _volumeBar = new TrackBar
        {
            Location = new Point(530, 182),
            Size = new Size(120, 30),
            Minimum = 0,
            Maximum = 100,
            Value = 50,
            TickStyle = TickStyle.None,
            BackColor = _darkBg,
            ForeColor = _accentColor
        };

        _mainPanel.Controls.AddRange(new Control[]
        {
            _visualization,
            _lblCurrentTime, _lblTotalTime, _progressBar,
            _btnPrev, _btnPlayPause, _btnStop, _btnNext,
            _lblVolume, _volumeBar
        });

        // ─── 底部播放列表面板 ────────────────────────────
        _playlistPanel = new Panel
        {
            Location = new Point(0, _menuStrip.Height + _titleBar.Height + _mainPanel.Height),
            Size = new Size(1000, 220),
            BackColor = _panelBg
        };

        var playlistHeader = new Label
        {
            Text = "📋 播放列表",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = _fgColor,
            Location = new Point(15, 8),
            Size = new Size(200, 25)
        };

        var clearBtn = new Button
        {
            Text = "清空",
            FlatStyle = FlatStyle.Flat,
            ForeColor = _dimColor,
            BackColor = Color.FromArgb(45, 45, 45),
            FlatAppearance = { BorderSize = 0 },
            Location = new Point(800, 6),
            Size = new Size(60, 25),
            Font = new Font("Segoe UI", 9f),
            Cursor = Cursors.Hand
        };
        clearBtn.Click += (_, _) => { _playlist.Clear(); UpdatePlaylistUI(); };

        var removeBtn = new Button
        {
            Text = "移除",
            FlatStyle = FlatStyle.Flat,
            ForeColor = _dimColor,
            BackColor = Color.FromArgb(45, 45, 45),
            FlatAppearance = { BorderSize = 0 },
            Location = new Point(870, 6),
            Size = new Size(60, 25),
            Font = new Font("Segoe UI", 9f),
            Cursor = Cursors.Hand
        };
        removeBtn.Click += (_, _) => RemoveSelectedItem();

        // 播放列表 ListView
        _listPlaylist = new ListView
        {
            Location = new Point(10, 35),
            Size = new Size(975, 175),
            View = View.Details,
            FullRowSelect = true,
            GridLines = false,
            BackColor = Color.FromArgb(38, 38, 38),
            ForeColor = _fgColor,
            BorderStyle = BorderStyle.None,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            MultiSelect = false,
            HideSelection = false,
            Font = new Font("Segoe UI", 9.5f)
        };
        _listPlaylist.Columns.Add("标题", 300);
        _listPlaylist.Columns.Add("艺术家", 200);
        _listPlaylist.Columns.Add("专辑", 200);
        _listPlaylist.Columns.Add("时长", 80);
        _listPlaylist.Columns.Add("大小", 100);
        _listPlaylist.SelectedIndexChanged += OnPlaylistSelectionChanged;
        _listPlaylist.DoubleClick += (_, _) =>
        {
            if (_listPlaylist.SelectedIndices.Count > 0)
                PlayAt(_listPlaylist.SelectedIndices[0]);
        };

        // 右键菜单
        _playlistMenu = new ContextMenuStrip();
        _playlistMenu.Items.Add("播放", null, (_, _) =>
            { if (_listPlaylist.SelectedIndices.Count > 0) PlayAt(_listPlaylist.SelectedIndices[0]); });
        _playlistMenu.Items.Add("从播放列表移除", null, (_, _) => RemoveSelectedItem());
        _playlistMenu.Items.Add(new ToolStripSeparator());
        _playlistMenu.Items.Add("在文件资源管理器中打开", null, (_, _) =>
        {
            if (_listPlaylist.SelectedIndices.Count > 0)
            {
                var idx = _listPlaylist.SelectedIndices[0];
                if (idx >= 0 && idx < _playlist.Count)
                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{_playlist[idx].FilePath}\"");
            }
        });
        _listPlaylist.ContextMenuStrip = _playlistMenu;

        // 拖放支持
        _listPlaylist.AllowDrop = true;
        _listPlaylist.DragEnter += (_, e) =>
        {
            if (e.Data!.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        };
        _listPlaylist.DragDrop += (_, e) =>
        {
            if (e.Data!.GetData(DataFormats.FileDrop) is string[] files)
                AddFilesToPlaylist(files);
        };

        _playlistPanel.Controls.AddRange(new Control[] { playlistHeader, clearBtn, removeBtn, _listPlaylist });

        // ─── 组装窗体 ────────────────────────────────────
        this.Controls.AddRange(new Control[]
        {
            _titleBar, _menuStrip, _sidePanel, _mainPanel, _playlistPanel
        });
    }

    /// <summary> 创建统一样式的控制按钮 </summary>
    private Button CreateControlButton(string text, int x, int y, Size? size = null)
    {
        var btn = new Button
        {
            Text = text,
            Font = new Font("Segoe UI", 18f, FontStyle.Regular),
            FlatStyle = FlatStyle.Flat,
            ForeColor = _fgColor,
            BackColor = Color.FromArgb(45, 45, 45),
            FlatAppearance = { BorderSize = 0, MouseOverBackColor = _btnHover },
            Location = new Point(x, y),
            Size = size ?? new Size(55, 42),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        // 播放按钮用醒目的蓝色
        if (text == "▶" || text == "⏸")
        {
            btn.BackColor = _btnPlayBg;
            btn.FlatAppearance.MouseOverBackColor = _btnPlayHover;
            btn.Size = size ?? new Size(65, 50);
            btn.Font = new Font("Segoe UI", 22f, FontStyle.Regular);
        }
        return btn;
    }

    /// <summary> 生成默认专辑封面图片 </summary>
    private Image CreateDefaultAlbumArt()
    {
        var bmp = new Bitmap(240, 240);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var bg = new LinearGradientBrush(
            new Point(0, 0), new Point(240, 240),
            Color.FromArgb(40, 40, 60), Color.FromArgb(20, 20, 40));
        g.FillRectangle(bg, 0, 0, 240, 240);

        using var font = new Font("Segoe UI", 72f, FontStyle.Bold);
        using var brush = new SolidBrush(Color.FromArgb(50, 0, 120, 215));
        g.DrawString("♪", font, brush, 50, 55);
        return bmp;
    }

    // ═══════════════════════════════════════════════════════
    //  事件绑定
    // ═══════════════════════════════════════════════════════

    private void SetupEvents()
    {
        // 播放器事件
        _player.PositionChanged += OnPositionChanged;
        _player.StateChanged += OnStateChanged;
        _player.PlaybackFinished += OnPlaybackFinished;

        // UI事件
        _progressBar.Scroll += (_, _) =>
            _player.Seek(_progressBar.Value / 1000.0);

        _volumeBar.Scroll += (_, _) =>
        {
            _player.Volume = _volumeBar.Value / 100f;
            _lblVolume.Text = _volumeBar.Value == 0 ? "🔇" :
                _volumeBar.Value < 30 ? "🔈" :
                _volumeBar.Value < 70 ? "🔉" : "🔊";
        };

        _btnPlayPause.Click += (_, _) => TogglePlayPause();
        _btnNext.Click += (_, _) => PlayNext();
        _btnPrev.Click += (_, _) => PlayPrevious();
        _btnStop.Click += (_, _) => _player.Stop();

        // UI更新定时器（用于刷新播放列表高亮等）
        _uiTimer = new System.Windows.Forms.Timer { Interval = 500 };
        _uiTimer.Tick += (_, _) => UpdatePlaylistHighlight();
        _uiTimer.Start();
    }

    // ═══════════════════════════════════════════════════════
    //  播放控制
    // ═══════════════════════════════════════════════════════

    private void TogglePlayPause()
    {
        if (_player.State == PlaybackState.Stopped)
        {
            if (_playlist.Count > 0)
            {
                if (_currentIndex < 0) _currentIndex = 0;
                PlayAt(_currentIndex);
            }
            else
            {
                OpenFile();
            }
        }
        else
        {
            _player.TogglePlayPause();
        }
    }

    private void PlayAt(int index)
    {
        if (index < 0 || index >= _playlist.Count) return;
        _currentIndex = index;
        var item = _playlist[index];
        _player.LoadAndPlay(item);
        UpdateNowPlaying(item);
        UpdatePlaylistHighlight();
    }

    private void PlayNext()
    {
        if (_playlist.Count == 0) return;
        _currentIndex = _playMode switch
        {
            PlayMode.Shuffle => _shuffleRandom.Next(_playlist.Count),
            _ => (_currentIndex + 1) % _playlist.Count
        };
        PlayAt(_currentIndex);
    }

    private void PlayPrevious()
    {
        if (_playlist.Count == 0) return;
        _currentIndex = _playMode == PlayMode.Shuffle
            ? _shuffleRandom.Next(_playlist.Count)
            : (_currentIndex - 1 + _playlist.Count) % _playlist.Count;
        PlayAt(_currentIndex);
    }

    // ═══════════════════════════════════════════════════════
    //  文件操作
    // ═══════════════════════════════════════════════════════

    private void OpenFile()
    {
        using var dialog = new OpenFileDialog
        {
            Multiselect = true,
            Filter = "音频文件|*.mp3;*.wav;*.flac;*.aac;*.ogg;*.wma;*.m4a|视频文件|*.mp4;*.avi;*.mkv;*.wmv|所有媒体文件|*.mp3;*.wav;*.flac;*.aac;*.ogg;*.wma;*.m4a;*.mp4;*.avi;*.mkv;*.wmv|所有文件|*.*"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
            AddFilesToPlaylist(dialog.FileNames);
    }

    private void OpenFolder()
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "选择包含媒体文件的文件夹"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            var extensions = new HashSet<string> { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".m4a", ".mp4", ".avi", ".mkv", ".wmv" };
            var files = Directory.EnumerateFiles(dialog.SelectedPath, "*.*", SearchOption.AllDirectories)
                .Where(f => extensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f)
                .ToArray();
            AddFilesToPlaylist(files);
        }
    }

    private void AddFilesToPlaylist(string[] files)
    {
        if (files.Length == 0) return;
        foreach (var file in files)
        {
            // 去重
            if (_playlist.Any(m => m.FilePath.Equals(file, StringComparison.OrdinalIgnoreCase)))
                continue;
            _playlist.Add(MediaItem.FromFile(file));
        }
        UpdatePlaylistUI();

        // 自动播放第一首
        if (_player.State == PlaybackState.Stopped && _playlist.Count > 0)
        {
            _currentIndex = 0;
            PlayAt(0);
        }
    }

    private void RemoveSelectedItem()
    {
        if (_listPlaylist.SelectedIndices.Count == 0) return;
        var idx = _listPlaylist.SelectedIndices[0];
        if (idx >= 0 && idx < _playlist.Count)
        {
            _playlist.RemoveAt(idx);
            if (idx <= _currentIndex) _currentIndex--;
            UpdatePlaylistUI();
        }
    }

    // ═══════════════════════════════════════════════════════
    //  播放列表持久化
    // ═══════════════════════════════════════════════════════

    private void SavePlaylist()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "播放列表文件|*.m3u8|所有文件|*.*",
            FileName = "我的播放列表.m3u8"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            var lines = _playlist.Select(m => m.FilePath).ToArray();
            File.WriteAllLines(dialog.FileName, lines);
            MessageBox.Show($"播放列表已保存：{_playlist.Count} 首歌曲", "保存成功",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void LoadPlaylist()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "播放列表文件|*.m3u8;*.m3u;*.wpl;*.zpl|所有文件|*.*"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            var lines = File.ReadAllLines(dialog.FileName);
            var files = lines.Where(l => !l.StartsWith('#') && File.Exists(l)).ToArray();
            AddFilesToPlaylist(files);
        }
    }

    private void LoadSavedPlaylist()
    {
        // 启动时尝试加载上次的播放列表
        var lastPlaylist = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MediaPlayer", "last_playlist.m3u8");
        if (File.Exists(lastPlaylist))
        {
            try
            {
                var files = File.ReadAllLines(lastPlaylist)
                    .Where(l => !l.StartsWith('#') && File.Exists(l)).ToArray();
                if (files.Length > 0) AddFilesToPlaylist(files);
            }
            catch { /* 忽略 */ }
        }
    }

    private void SaveCurrentPlaylist()
    {
        try
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MediaPlayer");
            Directory.CreateDirectory(dir);
            File.WriteAllLines(Path.Combine(dir, "last_playlist.m3u8"),
                _playlist.Select(m => m.FilePath));
        }
        catch { /* 忽略 */ }
    }

    // ═══════════════════════════════════════════════════════
    //  UI 更新
    // ═══════════════════════════════════════════════════════

    private void UpdateNowPlaying(MediaItem item)
    {
        _lblTitle.Text = item.Title;
        _lblArtist.Text = item.Artist;
        _lblAlbum.Text = item.Album;
        _titleBar.TitleText = $"♪ 正在播放：{item.Title} — {item.Artist}";

        // 尝试加载专辑封面（从同目录的 cover.jpg 或 folder.jpg）
        var dir = Path.GetDirectoryName(item.FilePath);
        if (dir != null)
        {
            var coverFiles = new[] { "cover.jpg", "folder.jpg", "album.jpg", "Cover.jpg", "Folder.jpg" };
            var cover = coverFiles.Select(f => Path.Combine(dir, f)).FirstOrDefault(File.Exists);
            if (cover != null)
            {
                try { _albumArt.Image = Image.FromFile(cover); } catch { }
            }
            else
            {
                _albumArt.Image?.Dispose();
                _albumArt.Image = CreateDefaultAlbumArt();
            }
        }
    }

    private void UpdatePlaylistUI()
    {
        _listPlaylist.BeginUpdate();
        _listPlaylist.Items.Clear();
        foreach (var item in _playlist)
        {
            var lvi = new ListViewItem(item.Title);
            lvi.SubItems.Add(item.Artist);
            lvi.SubItems.Add(item.Album);
            lvi.SubItems.Add(item.DurationFormatted);
            lvi.SubItems.Add(item.FileSizeFormatted);
            lvi.Tag = item;
            _listPlaylist.Items.Add(lvi);
        }
        _listPlaylist.EndUpdate();
    }

    private void UpdatePlaylistHighlight()
    {
        for (int i = 0; i < _listPlaylist.Items.Count; i++)
        {
            _listPlaylist.Items[i].BackColor = (i == _currentIndex)
                ? _highlightBlue
                : Color.FromArgb(38, 38, 38);
        }
    }

    private void OnPositionChanged(object? sender, double seconds)
    {
        if (this.IsHandleCreated)
            this.BeginInvoke(() =>
            {
                var total = _player.TotalDurationSeconds;
                _progressBar.Value = total > 0 ? (int)(seconds / total * 1000) : 0;
                _lblCurrentTime.Text = TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss");
                _lblTotalTime.Text = TimeSpan.FromSeconds(total).ToString(@"mm\:ss");
            });
    }

    private void OnStateChanged(object? sender, PlaybackState state)
    {
        if (this.IsHandleCreated)
            this.BeginInvoke(() =>
            {
                _btnPlayPause.Text = state == PlaybackState.Playing ? "⏸" : "▶";
                _visualization.SetPlaying(state == PlaybackState.Playing);
            });
    }

    private void OnPlaybackFinished(object? sender, EventArgs e)
    {
        if (this.IsHandleCreated)
            this.BeginInvoke(() =>
            {
                if (_playMode == PlayMode.RepeatOne)
                {
                    PlayAt(_currentIndex);
                }
                else if (_currentIndex < _playlist.Count - 1 || _playMode == PlayMode.Shuffle)
                {
                    PlayNext();
                }
                else
                {
                    _player.Stop();
                    _progressBar.Value = 0;
                    _lblCurrentTime.Text = "00:00";
                }
            });
    }

    private void OnPlaylistSelectionChanged(object? sender, EventArgs e)
    {
        // 双击通过 DoubleClick 事件处理
    }

    // ═══════════════════════════════════════════════════════
    //  窗口生命周期
    // ═══════════════════════════════════════════════════════

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        SaveCurrentPlaylist();
        _player.Dispose();
        _db.Dispose();
        _uiTimer.Dispose();
        base.OnFormClosing(e);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        // 调整布局
        if (_playlistPanel != null)
        {
            _playlistPanel.Width = this.ClientSize.Width;
            _playlistPanel.Location = new Point(0,
                _menuStrip.Height + _titleBar.Height + _mainPanel.Height);
            _listPlaylist.Width = this.ClientSize.Width - 25;
        }
        if (_mainPanel != null)
        {
            _mainPanel.Width = this.ClientSize.Width - 280;
        }
        if (_visualization != null)
        {
            _visualization.Width = _mainPanel?.ClientSize.Width - 25 ?? 695;
        }
    }
}
