namespace MediaPlayer.Models;

/// <summary>
/// 播放列表数据模型
/// </summary>
public class PlaylistInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "默认播放列表";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<MediaItem> Items { get; set; } = new();
    public int ItemCount => Items.Count;
    public TimeSpan TotalDuration
    {
        get
        {
            var total = TimeSpan.Zero;
            foreach (var item in Items)
                total = total.Add(item.Duration);
            return total;
        }
    }
    public string TotalDurationFormatted =>
        TotalDuration.TotalHours >= 1
            ? TotalDuration.ToString(@"h\:mm\:ss")
            : TotalDuration.ToString(@"mm\:ss");
}
