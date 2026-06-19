using System.ComponentModel;

namespace MediaPlayer.Controls;

/// <summary>
/// 自定义标题栏控件 - 实现现代化窗口标题栏
/// 涵盖课程知识点：WinForm 自定义控件绘制、事件处理
/// </summary>
[DesignerCategory("Code")]
public class ModernTitleBar : Control
{
    private bool _isDragging;
    private Point _dragStart;

    // 主题色
    private readonly Color _bgColor = Color.FromArgb(32, 32, 32);
    private readonly Color _fgColor = Color.FromArgb(200, 200, 200);
    private readonly Color _hoverColor = Color.FromArgb(50, 50, 50);
    private readonly Color _closeHoverColor = Color.FromArgb(196, 43, 28);
    private readonly Color _accentColor = Color.FromArgb(0, 120, 215);

    private bool _closeHovered;
    private bool _maxHovered;
    private bool _minHovered;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string TitleText { get; set; } = "媒体播放器";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool CanMaximize { get; set; } = true;

    // 按钮区域
    private Rectangle CloseRect => new(Width - 46, 0, 46, Height);
    private Rectangle MaxRect => new(Width - 92, 0, 46, Height);
    private Rectangle MinRect => new(Width - 138, 0, 46, Height);

    public ModernTitleBar()
    {
        Height = 32;
        Dock = DockStyle.Top;
        DoubleBuffered = true;
        Cursor = Cursors.Default;

        // 确保窗体无边框后可拖动
        this.MouseDown += TitleBar_MouseDown;
        this.MouseMove += TitleBar_MouseMove;
        this.MouseUp += TitleBar_MouseUp;
    }

    protected override void OnCreateControl()
    {
        base.OnCreateControl();
        _targetForm = FindForm();
        if (_targetForm != null)
        {
            _targetForm.FormBorderStyle = FormBorderStyle.Sizable;
        }
    }

    private Form? _targetForm;

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // 背景
        using var bgBrush = new SolidBrush(_bgColor);
        g.FillRectangle(bgBrush, ClientRectangle);

        // 底部1px高光线
        using var linePen = new Pen(Color.FromArgb(60, 60, 60));
        g.DrawLine(linePen, 0, Height - 1, Width, Height - 1);

        // 图标（音符符号）
        using var iconFont = new Font("Segoe UI", 11f, FontStyle.Regular);
        using var iconBrush = new SolidBrush(_accentColor);
        g.DrawString("♪", iconFont, iconBrush, 12, 6);

        // 标题
        using var titleFont = new Font("Segoe UI", 10f, FontStyle.Regular);
        using var titleBrush = new SolidBrush(_fgColor);
        g.DrawString(TitleText, titleFont, titleBrush, 32, 6);

        // ─── 窗口按钮 ─────────────────────────────────────
        // 最小化
        var minColor = _minHovered ? _hoverColor : Color.Transparent;
        using var minBrush = new SolidBrush(minColor);
        g.FillRectangle(minBrush, MinRect);
        using var minPen = new Pen(Color.FromArgb(180, 180, 180), 1.5f);
        g.DrawLine(minPen, MinRect.X + 14, MinRect.Y + 20, MinRect.X + 32, MinRect.Y + 20);

        // 最大化/还原
        var maxColor = _maxHovered ? _hoverColor : Color.Transparent;
        using var maxBrush = new SolidBrush(maxColor);
        g.FillRectangle(maxBrush, MaxRect);
        using var maxPen = new Pen(Color.FromArgb(180, 180, 180), 1.5f);
        g.DrawRectangle(maxPen, MaxRect.X + 13, MaxRect.Y + 11, 20, 12);

        // 关闭
        var closeColor = _closeHovered ? _closeHoverColor : Color.Transparent;
        using var closeBrush = new SolidBrush(closeColor);
        g.FillRectangle(closeBrush, CloseRect);
        using var closePen = new Pen(_closeHovered ? Color.White : Color.FromArgb(180, 180, 180), 1.8f);
        g.DrawLine(closePen, CloseRect.X + 14, CloseRect.Y + 12, CloseRect.X + 32, CloseRect.Y + 20);
        g.DrawLine(closePen, CloseRect.X + 32, CloseRect.Y + 12, CloseRect.X + 14, CloseRect.Y + 20);
    }

    private void TitleBar_MouseMove(object? sender, MouseEventArgs e)
    {
        // 按钮悬停状态
        _closeHovered = CloseRect.Contains(e.Location);
        _maxHovered = CanMaximize && MaxRect.Contains(e.Location);
        _minHovered = MinRect.Contains(e.Location);

        // 窗口拖动
        if (_isDragging && _targetForm != null)
        {
            var delta = new Point(e.X - _dragStart.X, e.Y - _dragStart.Y);
            _targetForm.Location = new Point(_targetForm.Location.X + delta.X, _targetForm.Location.Y + delta.Y);
        }

        Cursor = (_closeHovered || _maxHovered || _minHovered) ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    private void TitleBar_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            // 按钮点击
            if (_closeHovered && _targetForm != null) { _targetForm.Close(); return; }
            if (_maxHovered && _targetForm != null && CanMaximize)
            {
                _targetForm.WindowState = _targetForm.WindowState == FormWindowState.Maximized
                    ? FormWindowState.Normal : FormWindowState.Maximized;
                return;
            }
            if (_minHovered && _targetForm != null)
            {
                _targetForm.WindowState = FormWindowState.Minimized;
                return;
            }

            // 开始拖动窗口
            _isDragging = true;
            _dragStart = e.Location;
        }
    }

    private void TitleBar_MouseUp(object? sender, MouseEventArgs e)
    {
        _isDragging = false;
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _closeHovered = _maxHovered = _minHovered = false;
        Invalidate();
    }

    protected override void OnDoubleClick(EventArgs e)
    {
        base.OnDoubleClick(e);
        if (_targetForm != null && CanMaximize)
        {
            _targetForm.WindowState = _targetForm.WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal : FormWindowState.Maximized;
        }
    }
}
