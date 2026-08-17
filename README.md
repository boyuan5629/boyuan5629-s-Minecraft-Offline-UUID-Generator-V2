# boyuan5629-s-Minecraft-Offline-UUID-Generator-V2

[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)](https://dotnet.microsoft.com/)
[![Windows](https://img.shields.io/badge/Platform-Windows-blue.svg)](https://www.microsoft.com/windows)

> Minecraft 离线模式 UUID 生成与批量导出工具 —— V2 重构版本

## 项目简介

**boyuan5629-s-Minecraft-Offline-UUID-Generator-V2**（简称 BMOUG2）是一个用于生成 Minecraft 离线模式 UUID 并批量导出到多个服务器白名单的 Windows 桌面工具。这是对 [第一代项目](https://github.com/boyuan5629/boyuan5629-s-Minecraft-offline-UUID-generator) 的完全重构版本。

### 主要特性

- **三种交互模式**：
  
  - **GUI** - 图形化界面，直观易用
  - **TUI** - 终端用户界面，支持键盘操作
  - **CLI** - 命令行模式，适合脚本集成

- **核心功能**：
  
  - 根据玩家名生成离线模式 UUID（符合 Minecraft 规范）
  - 批量导出到多个服务器白名单（`whitelist.json`）
  - 自动扫描服务器目录，识别包含白名单的服务端
  - 多语言支持（可动态加载语言文件）
  - 异步任务处理，界面不卡顿

## 快速开始

### 系统要求

- Windows 操作系统（暂不考虑跨平台）
- [.NET 10.0 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) 或更高版本 ([Releases](https://github.com/boyuan5629/boyuan5629-s-Minecraft-Offline-UUID-Generator-V2/releases)下载的版本内置.NET 10)

### 下载与安装

1. 从 [Releases](https://github.com/boyuan5629/boyuan5629-s-Minecraft-Offline-UUID-Generator-V2/releases) 页面下载最新版本
2. 解压到任意目录（不建议解压到磁盘根目录，以避免递归遍历问题）
3. 运行 `BMOUG2.exe`

### 基本使用

#### GUI 模式（默认）

直接双击运行 `BMOUG2.exe` 即可进入图形界面：

1. 在输入框中输入玩家名
2. 点击生成 UUID
3. 点击刷新扫描服务器目录
4. 勾选需要导出的服务器
5. 批量导出

#### TUI 模式

```bash
BMOUG2 --TUI
```

终端交互界面，支持键盘快捷键：

- `Tab` - 切换焦点
- `Enter` - 执行当前焦点操作
- `F5` - 刷新
- `Esc` - 退出

#### CLI 模式

```bash
# 生成 UUID
BMOUG2 --CLI --player "Steve" --uuid

# 生成并导出到指定服务器
BMOUG2 --CLI --player "Steve" --uuid --export ./server1 ./server2

# 查看帮助
BMOUG2 --CLI --help
```

### 命令行选项

| 参数                              | 说明              |
| ------------------------------- | --------------- |
| `--GUI`                         | 启动图形界面（默认）      |
| `--TUI`                         | 启动终端界面          |
| `--CLI`                         | 启动命令行模式         |
| `--player, -p <name>`           | 指定玩家名           |
| `--uuid, -u`                    | 生成并输出 UUID      |
| `--export, -e <path...>`        | 导出到指定服务器目录      |
| `--help, -h, /?`                | 显示帮助信息          |
| `--version, -v`                 | 显示版本信息          |
| `--lang <code>`                 | 指定语言（如 `zh_cn`） |
| `--seekfolder <path>`           | 指定服务器搜索目录       |
| `--DisableRootDirectoryWarning` | 禁用根目录警告         |

## 项目结构

```
BMOUG2/
├── BMOUG2._Entrance/          # 程序入口
│   └── Program.cs             # 主入口，参数解析
├── BMOUG2.Core/               # 核心业务逻辑
│   ├── Languages/                 # 语言文件
│   │   ├── en_us.json             # 英语
│   │   └── zh_cn.json             # 简体中文
│   ├── GenerateUUID.cs        # UUID 生成器
│   ├── Write_to_whitelist.cs  # 白名单写入
│   ├── Language.cs            # 多语言支持
│   └── Variable.cs            # 全局变量
├── BMOUG2.GUI/                # 图形界面
│   ├── MainW.cs               # 主窗体逻辑
│   └── MainW.Designer.cs      # 窗体设计器
├── BMOUG2.TUI/                # 终端界面
│   ├── TUIMain.cs             # TUI 主逻辑
│   ├── TUIData.cs             # TUI 数据模型
│   └── TabFocus.cs            # 焦点枚举
└── BMOUG2.CLI/                # 命令行界面
    ├── CLIMain.cs             # CLI 主逻辑
    └── ExitCodes.cs           # 退出码定义
```

## 技术栈

| 组件  | 技术                                           |
| --- | -------------------------------------------- |
| 框架  | .NET 10.0                                    |
| UI  | Windows Forms (GUI)                          |
| 并发  | TaskQueue(boyuan5629 codebase) + async/await |
| 本地化 | JSON 语言文件                                    |
| 许可证 | Apache-2.0                                   |

## 许可证

本项目使用 **Apache License 2.0** 许可证。

> 注意：第一代项目（[boyuan5629-s-Minecraft-offline-UUID-generator](https://github.com/boyuan5629/boyuan5629-s-Minecraft-offline-UUID-generator)）仍使用 **MIT** 许可证，两者互不影响。

```
Copyright 2026 boyuan5629

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
```

## 贡献指南

1. Fork 本仓库
2. 创建你的特性分支 (`git checkout -b feature/AmazingFeature`)
3. 提交你的更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 打开一个 Pull Request

## 联系方式

- 作者：boyuan5629 (pragmaonce1@outlook.com)
- 项目地址：https://github.com/boyuan5629/boyuan5629-s-Minecraft-Offline-UUID-Generator-V2
- 一代项目：https://github.com/boyuan5629/boyuan5629-s-Minecraft-offline-UUID-generator

## 致谢

- [Minecraft](https://www.minecraft.net/) - 游戏本体
- 所有使用和反馈本项目的用户

---

**⭐ 如果这个项目对你有帮助，请给一个 Star！**
