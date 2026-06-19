using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace MediaPlayer.Controls;

/// <summary>
/// 音频可视化控件 - 实时显示音频频谱柱状图
/// 涵盖课程知识点：GDI+ 绘图、定时器控制、双缓冲技术
/// </summary>
[DesignerCategory("Code")]
public class VisualizationControl : Control
{
    private readonly System.Windows.Forms.Timer _timer;
    private readonly Random _random = new();
    private float[] _bars = new float[32];
    private Color[] _colors;
    private bool _isPlaying;

    // 主题色
    private readonly Color _bgColor = Color.FromArgb(24, 24, 24);
    private readonly Color _barBaseColor = Color.FromArgb(66, 133, 244);
    private readonly Color _barPeakColor = Color.FromArgb(100, 200, 255);

    public VisualizationControl()
    {
        DoubleBuffered = true;
        Height = 80;
        _timer = new System.Windows.Forms.Timer { Interval = 80 };
        _timer.Tick += OnTimerTick;

        // 每根柱子的颜色渐变
        _colors = new Color[32];
        for (int i = 0; i < 32; i++)
        {
            int r = Math.Clamp(0 + i * 4, 0, 200);
            int g = Math.Clamp(120 - i * 2, 30, 200);
            int b = Math.Clamp(215 + i * 1, 100, 255);
            _colors[i] = Color.FromArgb(r, g, b);
        }
    }

    /// <summary> 设置播放状态来控制动画启停 </summary>
    public void SetPlaying(bool playing)
    {
        _isPlaying = playing;
        if (playing) _timer.Start();
        else _timer.Stop();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (!_isPlaying)
        {
            // 逐渐归零
            for (int i = 0; i < _bars.Length; i++)
                _bars[i] = Math.Max(0, _bars[i] - 0.05f);
        }
        else
        {
            // 模拟频谱数据（实际项目中可用 NAudio 的 SampleProvider 做 FFT）
            for (int i = 0; i < _bars.Length; i++)
            {
                float target = (float)_random.NextDouble();
                // 低频部分幅度更大（模拟真实音频特性）
                if (i < 4) target *= 1.0f;
                else if (i < 8) target *= 0.9f;
                else if (i < 16) target *= 0.7f;
                else target *= 0.5f;

                // 平滑过渡
                _bars[i] = _bars[i] * 0.7f + target * 0.3f;
            }
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // 背景
        using var bgBrush = new SolidBrush(_bgColor);
        g.FillRectangle(bgBrush, ClientRectangle);

        if (_bars.Length == 0) return;

        int barCount = _bars.Length;
        int width = ClientSize.Width;
        int height = ClientSize.Height;
        int padding = 2;
        int barWidth = (width - padding * (barCount + 1)) / barCount;

        if (barWidth < 2) return;

        for (int i = 0; i < barCount; i++)
        {
            float barHeight = _bars[i] * height * 0.85f;
            int x = padding + i * (barWidth + padding);
            int y = height - (int)barHeight;

            // 柱状体（圆角效果）
            var barRect = new Rectangle(x, y, barWidth, (int)barHeight);
            if (barRect.Height > 0)
            {
                using var barBrush = new LinearGradientBrush(
                    new Point(0, y), new Point(0, height),
                    _colors[i], ControlPaint.Dark(_colors[i], 0.3f));
                g.FillRectangle(barBrush, barRect);

                // 柱顶高光线
                using var topPen = new Pen(Color.FromArgb(120, 255, 255, 255));
                g.DrawLine(topPen, x, y, x + barWidth, y);
            }
        }

        // 底部发光效果
        using var glowBrush = new LinearGradientBrush(
            new Point(0, height - 15), new Point(0, height),
            Color.FromArgb(0, 0, 120, 215), Color.FromArgb(0, 0, 0, 0));
        g.FillRectangle(glowBrush, 0, height - 15, width, 15);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    /// <summary> 释放定时器资源 </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
