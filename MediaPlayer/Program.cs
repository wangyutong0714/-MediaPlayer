using MediaPlayer.Forms;

namespace MediaPlayer;

/// <summary>
/// 程序入口 - 媒体播放器
/// Windows程序设计 期末作业
/// </summary>
static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
