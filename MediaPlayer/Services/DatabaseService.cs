using Microsoft.Data.Sqlite;
using MediaPlayer.Models;

namespace MediaPlayer.Services;

/// <summary>
/// 数据库服务 - 使用 SQLite 管理播放列表持久化
/// 涵盖课程知识点：数据库连接与处理
/// </summary>
public class DatabaseService : IDisposable
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MediaPlayer", "mediaplayer.db");
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
        _connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    /// <summary> 初始化数据库表结构 </summary>
    private void InitializeDatabase()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS playlists (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime'))
            );

            CREATE TABLE IF NOT EXISTS playlist_items (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PlaylistId INTEGER NOT NULL,
                FilePath TEXT NOT NULL,
                Title TEXT,
                Artist TEXT,
                Album TEXT,
                Duration TEXT,
                AddedAt TEXT NOT NULL DEFAULT (datetime('now','localtime')),
                FOREIGN KEY (PlaylistId) REFERENCES playlists(Id) ON DELETE CASCADE
            );
            """;
        cmd.ExecuteNonQuery();
    }

    /// <summary> 获取所有播放列表 </summary>
    public List<PlaylistInfo> GetAllPlaylists()
    {
        var playlists = new List<PlaylistInfo>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, CreatedAt FROM playlists ORDER BY CreatedAt DESC";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            playlists.Add(new PlaylistInfo
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                CreatedAt = DateTime.Parse(reader.GetString(2))
            });
        }
        return playlists;
    }

    /// <summary> 获取播放列表中的所有媒体项 </summary>
    public List<MediaItem> GetPlaylistItems(int playlistId)
    {
        var items = new List<MediaItem>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, FilePath, Title, Artist, Album, Duration FROM playlist_items WHERE PlaylistId = @pid ORDER BY Id";
        cmd.Parameters.AddWithValue("@pid", playlistId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new MediaItem
            {
                Id = reader.GetInt32(0),
                FilePath = reader.GetString(1),
                Title = reader.IsDBNull(2) ? "未知标题" : reader.GetString(2),
                Artist = reader.IsDBNull(3) ? "未知艺术家" : reader.GetString(3),
                Album = reader.IsDBNull(4) ? "未知专辑" : reader.GetString(4),
                Duration = reader.IsDBNull(5) ? TimeSpan.Zero : TimeSpan.Parse(reader.GetString(5))
            });
        }
        return items;
    }

    /// <summary> 创建新的播放列表 </summary>
    public int CreatePlaylist(string name)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO playlists (Name) VALUES (@name)";
        cmd.Parameters.AddWithValue("@name", name);
        cmd.ExecuteNonQuery();

        cmd.CommandText = "SELECT last_insert_rowid()";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary> 往播放列表添加媒体项 </summary>
    public void AddItemToPlaylist(int playlistId, MediaItem item)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO playlist_items (PlaylistId, FilePath, Title, Artist, Album, Duration)
            VALUES (@pid, @path, @title, @artist, @album, @duration)
            """;
        cmd.Parameters.AddWithValue("@pid", playlistId);
        cmd.Parameters.AddWithValue("@path", item.FilePath);
        cmd.Parameters.AddWithValue("@title", item.Title);
        cmd.Parameters.AddWithValue("@artist", item.Artist);
        cmd.Parameters.AddWithValue("@album", item.Album);
        cmd.Parameters.AddWithValue("@duration", item.Duration.ToString());
        cmd.ExecuteNonQuery();
    }

    /// <summary> 删除播放列表 </summary>
    public void DeletePlaylist(int playlistId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        // 级联删除, 先删子项再删父项
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM playlist_items WHERE PlaylistId = @pid";
        cmd.Parameters.AddWithValue("@pid", playlistId);
        cmd.ExecuteNonQuery();

        cmd.CommandText = "DELETE FROM playlists WHERE Id = @pid";
        cmd.ExecuteNonQuery();
    }

    /// <summary> 清空播放列表 </summary>
    public void ClearPlaylist(int playlistId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM playlist_items WHERE PlaylistId = @pid";
        cmd.Parameters.AddWithValue("@pid", playlistId);
        cmd.ExecuteNonQuery();
    }

    /// <summary> 从播放列表中移除指定项 </summary>
    public void RemoveItem(int itemId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM playlist_items WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", itemId);
        cmd.ExecuteNonQuery();
    }

    public void Dispose()
    {
        // SQLite 连接池会自动清理
        GC.SuppressFinalize(this);
    }
}
