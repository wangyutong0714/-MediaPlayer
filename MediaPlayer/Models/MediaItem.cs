namespace MediaPlayer.Models;

/// <summary>
/// 媒体文件数据模型 - 表示一个音频或视频文件
/// </summary>
public class MediaItem
{
    public int Id { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string Title { get; set; } = "未知标题";
    public string Artist { get; set; } = "未知艺术家";
    public string Album { get; set; } = "未知专辑";
    public TimeSpan Duration { get; set; } = TimeSpan.Zero;
    public string FileType => Path.GetExtension(FilePath).ToLowerInvariant();
    public bool IsVideo => new[] { ".mp4", ".avi", ".mkv", ".wmv", ".mov", ".flv" }.Contains(FileType);

    /// <summary> 获取文件大小（人类可读格式）</summary>
    public string FileSizeFormatted
    {
        get
        {
            if (!File.Exists(FilePath)) return "文件不存在";
            var info = new FileInfo(FilePath);
            return info.Length switch
            {
                < 1024 => $"{info.Length} B",
                < 1024 * 1024 => $"{info.Length / 1024.0:F1} KB",
                < 1024 * 1024 * 1024 => $"{info.Length / (1024.0 * 1024):F1} MB",
                _ => $"{info.Length / (1024.0 * 1024 * 1024):F2} GB"
            };
        }
    }

    /// <summary> 显示名称（在播放列表中展示）</summary>
    public string DisplayName => $"{Title} - {Artist}";

    /// <summary> 格式化时长 </summary>
    public string DurationFormatted => Duration.TotalHours >= 1
        ? Duration.ToString(@"h\:mm\:ss")
        : Duration.ToString(@"mm\:ss");

    /// <summary> 从文件路径提取元数据 </summary>
    public static MediaItem FromFile(string filePath)
    {
        var item = new MediaItem { FilePath = filePath };
        try
        {
            var name = Path.GetFileNameWithoutExtension(filePath);
            // 尝试从文件名解析 "艺术家 - 标题" 格式
            var parts = name.Split(new[] { " - ", " -", "- ", "–", "—" }, StringSplitOptions.None);
            if (parts.Length >= 2)
            {
                item.Artist = parts[0].Trim();
                item.Title = string.Join(" - ", parts.Skip(1)).Trim();
            }
            else
            {
                item.Title = name;
            }

            // 尝试用 TagLib# 读取元数据（如果安装了该库）
            // 此处用文件属性补充
            if (File.Exists(filePath))
            {
                var mediaInfo = new FileInfo(filePath);
                // 通过 Shell 获取时长很复杂，NAudio 层会补充
            }
        }
        catch { /* 忽略元数据读取错误 */ }
        return item;
    }
}
