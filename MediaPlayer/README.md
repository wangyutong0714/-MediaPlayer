# ♪ 媒体播放器 — Windows程序设计期末作业

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)
![C#](https://img.shields.io/badge/C%23-13-239120)
![WinForms](https://img.shields.io/badge/Platform-WinForms-blue)

基于 **.NET 9 WinForms + NAudio + SQLite** 的桌面音频播放器。

## ✨ 功能特性

- 🎵 **音频播放** — 支持 MP3、WAV、FLAC、AAC、OGG 等常见格式
- 🎮 **播放控制** — 播放/暂停/停止/上一曲/下一曲
- 📊 **频谱可视化** — 32 柱动态频谱图，暗色主题
- 📋 **播放列表** — 列表管理，拖放支持，高亮当前播放项
- 💾 **持久化** — 保存/加载 m3u8 播放列表
- 🔁 **播放模式** — 顺序播放 / 单曲循环 / 随机播放
- 🎨 **暗色主题** — 自定义标题栏，现代化 UI 设计

## 🛠️ 技术栈

| 技术 | 用途 |
|------|------|
| C# 13 / .NET 9 | 编程语言与运行时 |
| WinForms | 桌面 UI 框架 |
| NAudio 2.2.1 | 音频播放引擎 |
| SQLite | 数据持久化 |
| GDI+ | 自定义控件绘制 |

## 📁 项目结构

```
MediaPlayer/
├── Forms/          # 窗体（MainForm, AboutForm）
├── Controls/       # 自定义控件（TitleBar, Visualization）
├── Models/         # 数据模型（MediaItem, PlaylistInfo）
├── Services/       # 服务层（PlayerService, DatabaseService）
├── Project_Proposal.md
├── Testing_Report.md
└── README.md
```

## 🚀 运行方式

```bash
cd MediaPlayer
dotnet restore
dotnet run
```

## 📝 项目文档

- [项目方案](Project_Proposal.md)
- [测试报告](Testing_Report.md)
