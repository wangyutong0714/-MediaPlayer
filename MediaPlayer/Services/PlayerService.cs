using NAudio.Wave;
using MediaPlayer.Models;

namespace MediaPlayer.Services;

/// <summary>
/// 媒体播放服务 - 基于 NAudio 的音频播放引擎
/// 涵盖课程知识点：多媒体处理、并发控制（异步操作、事件驱动）
/// </summary>
public class PlayerService : IDisposable
{
    private WaveOutEvent? _outputDevice;
    private AudioFileReader? _audioFile;
    private System.Threading.Timer? _positionTimer;
    private float _volume = 0.5f;

    /// <summary> 当前播放的媒体项 </summary>
    public MediaItem? CurrentItem { get; private set; }

    /// <summary> 播放状态 </summary>
    public PlaybackState State => _outputDevice?.PlaybackState ?? PlaybackState.Stopped;

    /// <summary> 当前播放位置（秒）</summary>
    public double CurrentPositionSeconds
    {
        get => _audioFile?.CurrentTime.TotalSeconds ?? 0;
        set { if (_audioFile != null) _audioFile.CurrentTime = TimeSpan.FromSeconds(value); }
    }

    /// <summary> 总时长（秒）</summary>
    public double TotalDurationSeconds => _audioFile?.TotalTime.TotalSeconds ?? 0;

    /// <summary> 音量 (0.0 - 1.0) </summary>
    public float Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0f, 1f);
            if (_outputDevice != null) _outputDevice.Volume = _volume;
        }
    }

    // ─── 事件 ───────────────────────────────────────────────

    public event EventHandler<double>? PositionChanged;
    public event EventHandler<PlaybackState>? StateChanged;
    public event EventHandler? PlaybackFinished;

    // ─── 公开方法 ───────────────────────────────────────────

    /// <summary> 加载并播放媒体文件 </summary>
    public void LoadAndPlay(MediaItem item)
    {
        Stop();
        CurrentItem = item;

        try
        {
            if (!File.Exists(item.FilePath))
                throw new FileNotFoundException("文件不存在", item.FilePath);

            _audioFile?.Dispose();
            _audioFile = new AudioFileReader(item.FilePath);
            item.Duration = _audioFile.TotalTime;

            _outputDevice?.Dispose();
            _outputDevice = new WaveOutEvent();
            _outputDevice.Init(_audioFile);
            _outputDevice.Volume = _volume;
            _outputDevice.PlaybackStopped += OnPlaybackStopped;

            Play();
            StartPositionTimer();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"无法播放文件：{ex.Message}", "播放错误",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary> 播放 </summary>
    public void Play()
    {
        if (_outputDevice?.PlaybackState == PlaybackState.Paused)
        {
            _outputDevice.Play();
        }
        else if (_outputDevice?.PlaybackState == PlaybackState.Stopped && _audioFile != null)
        {
            _outputDevice.Play();
        }
        OnStateChanged();
    }

    /// <summary> 暂停 </summary>
    public void Pause()
    {
        if (_outputDevice?.PlaybackState == PlaybackState.Playing)
        {
            _outputDevice.Pause();
            OnStateChanged();
        }
    }

    /// <summary> 切换播放/暂停 </summary>
    public void TogglePlayPause()
    {
        if (State == PlaybackState.Playing) Pause();
        else Play();
    }

    /// <summary> 停止 </summary>
    public void Stop()
    {
        _outputDevice?.Stop();
        StopPositionTimer();
        if (_outputDevice != null)
        {
            _outputDevice.PlaybackStopped -= OnPlaybackStopped;
        }
        OnStateChanged();
    }

    /// <summary> 跳转到指定百分比 (0.0 - 1.0) </summary>
    public void Seek(double percentage)
    {
        if (_audioFile != null)
        {
            var target = _audioFile.TotalTime.TotalSeconds * Math.Clamp(percentage, 0, 1);
            _audioFile.CurrentTime = TimeSpan.FromSeconds(target);
        }
    }

    // ─── 内部方法 ───────────────────────────────────────────

    private void StartPositionTimer()
    {
        StopPositionTimer();
        _positionTimer = new System.Threading.Timer(_ =>
        {
            if (_audioFile != null && State == PlaybackState.Playing)
            {
                PositionChanged?.Invoke(this, _audioFile.CurrentTime.TotalSeconds);
            }
        }, null, 0, 250); // 每 250ms 更新一次位置
    }

    private void StopPositionTimer()
    {
        _positionTimer?.Dispose();
        _positionTimer = null;
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        StopPositionTimer();
        // 自然播放结束
        if (_audioFile != null && _audioFile.CurrentTime >= _audioFile.TotalTime - TimeSpan.FromMilliseconds(500))
        {
            PlaybackFinished?.Invoke(this, EventArgs.Empty);
        }
        OnStateChanged();
    }

    private void OnStateChanged()
    {
        StateChanged?.Invoke(this, State);
    }

    /// <summary> 释放资源 </summary>
    public void Dispose()
    {
        Stop();
        _audioFile?.Dispose();
        _outputDevice?.Dispose();
        _positionTimer?.Dispose();
        GC.SuppressFinalize(this);
    }
}
