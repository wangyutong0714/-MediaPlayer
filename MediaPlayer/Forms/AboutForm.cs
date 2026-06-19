namespace MediaPlayer.Forms;

/// <summary>
/// 关于对话框
/// </summary>
public class AboutForm : Form
{
    public AboutForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "关于 媒体播放器";
        this.Size = new Size(400, 300);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = Color.FromArgb(30, 30, 30);
        this.ForeColor = Color.FromArgb(200, 200, 200);

        var lblTitle = new Label
        {
            Text = "♪ 媒体播放器 v1.0",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 120, 215),
            Location = new Point(100, 30),
            Size = new Size(280, 40),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblDesc = new Label
        {
            Text = "Windows 程序设计期末作业\n基于 NAudio 的音频播放器\n\n技术栈：C# WinForms + NAudio + SQLite",
            Font = new Font("Segoe UI", 10f),
            Location = new Point(100, 80),
            Size = new Size(280, 120),
            ForeColor = Color.FromArgb(180, 180, 180)
        };

        var lblCopyright = new Label
        {
            Text = "© 2026 软件工程 Windows程序设计课程",
            Font = new Font("Segoe UI", 9f),
            Location = new Point(30, 220),
            Size = new Size(340, 30),
            ForeColor = Color.FromArgb(120, 120, 120),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var iconLbl = new Label
        {
            Text = "♪",
            Font = new Font("Segoe UI", 40f, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 120, 215),
            Location = new Point(20, 30),
            Size = new Size(70, 70),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var btnOk = new Button
        {
            Text = "确定",
            Location = new Point(150, 220),
            Size = new Size(100, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            FlatAppearance = { BorderSize = 0 }
        };
        btnOk.Click += (_, _) => Close();

        Controls.AddRange(new Control[] { lblTitle, lblDesc, lblCopyright, iconLbl, btnOk });
    }
}
