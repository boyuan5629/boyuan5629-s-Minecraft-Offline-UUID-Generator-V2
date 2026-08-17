using BMOUG2.Core;
using BMOUG2.TUI;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Math;

namespace BMOUG2.TUI
{
    public static class TUIMain
    {
        // ---------------变量/常量--------------- //

        private static TUIData data = new();
        private static TabFocus _currentFocus = TabFocus.PlayerNameInput;

        // 每个焦点对应的处理逻辑
        private static readonly Dictionary<TabFocus, Action> FocusActions = new()
        {
            [TabFocus.PlayerNameInput] = () =>
            {
                if (!string.IsNullOrWhiteSpace(data.PlayerName) || Regex.IsMatch(data.PlayerName, @"^[A-Za-z_][A-Za-z0-9_]+$"))
                    data.UUID = GenerateUUID.GenerateOfflineUUID(data.PlayerName);
            },
            [TabFocus.UUIDGen] = () =>
            {
                if (!string.IsNullOrWhiteSpace(data.PlayerName) || Regex.IsMatch(data.PlayerName, @"^[A-Za-z_][A-Za-z0-9_]+$"))
                    data.UUID = GenerateUUID.GenerateOfflineUUID(data.PlayerName);
            },
            [TabFocus.serversList] = () =>
            {
                var servers = data.Servers.ToList();
                data.Servers[servers[pages * 5 + data.SelectedIndex].Key] = !data.Servers[servers[pages * 5 + data.SelectedIndex].Key];
            },
            [TabFocus.Export] = () =>
            {
                int total = 0, success = 0;
                data.IsTaskRunning = true;
                data.StatusMessage = "tui.status.exporting";
                TriggerRefresh();
                List<string> ExportList = [];
                foreach (var item in data.Servers)
                {
                    if (item.Value)
                    {
                        string s = item.Key;
                        if (!Directory.Exists(s))
                            s = Path.Combine(Variable.Seekfolder, s);
                        s = Path.Combine(s, "whitelist.json");
                        ExportList.Add(s);
                        total++;
                    }
                }

                foreach (var item in ExportList)
                {
                    try
                    {
                        Write_to_whitelist.AddToWhitelist(item, data.PlayerName, data.UUID);
                        success++;
                    }
                    catch { }
                    data.Progress = (int)(((double)success / (double)total) * 100.0);
                }
                data.StatusMessage = $"tui.status.export_completed|{success}|{total}";
                data.IsTaskRunning = false;
            },
            [TabFocus.SeekFolder] = () =>
            {
                if (SeekFolderBrowserDialog != null)
                {
                    SeekFolderBrowserDialog.SelectedPath = Path.GetFullPath(Variable.Seekfolder);
                    if (SeekFolderBrowserDialog.ShowDialog() == DialogResult.OK)
                        Variable.Seekfolder = SeekFolderBrowserDialog.SelectedPath;
                    TriggerRefresh();
                }
            },
            [TabFocus.Refresh] = () =>
            {
                data.IsTaskRunning = true;
                data.StatusMessage = "tui.status.searching";
                data.Servers.Clear();
                data.SelectedIndex = 0;
                pages = 0;
                var servers = new List<string>();
                string rootDirectory = Path.GetFullPath(Variable.Seekfolder);

                if (!Directory.Exists(rootDirectory))
                {
                    data.StatusMessage = "tui.error.invalid_seek_path";
                }

                foreach (string dir in Directory.EnumerateDirectories(rootDirectory, "*", SearchOption.TopDirectoryOnly))
                {
                    string whiteListPath = Path.Combine(dir, "whitelist.json");
                    if (File.Exists(whiteListPath))
                    {
                        string displayPath = Path.GetRelativePath(rootDirectory, dir);
                        data.Servers.Add(displayPath, false);
                    }
                }
                data.StatusMessage = $"gui.status.found_servers|{data.Servers.Count}";
                data.IsTaskRunning = false;
            },
            [TabFocus.Exit] = () => { Environment.Exit(0); }
        };

        // Tab 顺序（循环）
        private static readonly TabFocus[] TabOrder =
        [
            TabFocus.PlayerNameInput,
            TabFocus.UUIDGen,
            TabFocus.serversList,
            TabFocus.Export,
            TabFocus.Refresh,
            TabFocus.SeekFolder,
            TabFocus.Exit
        ];

        private static int pages = 0;

        private static Thread UIThread;
        private static readonly AutoResetEvent stop_signal = new(false);
        private static readonly AutoResetEvent refresh_signal = new(false);
        private static CancellationTokenSource _cts = new();
        private static FolderBrowserDialog SeekFolderBrowserDialog;

        // ----------------P/Invoke---------------- //
        [DllImport("user32.dll")]
        private static extern short GetKeyState(int nVirtKey);

        // ---------------初始化操作--------------- //

        static TUIMain()
        {
            Console.Write(Language.Get("tui.initialize"));
            UIThread = new Thread(Process) { IsBackground = true };
            UIThread.Start();
            SeekFolderBrowserDialog = new();
        }

        // ----------------工作线程---------------- //

        public static void Run()
        {
            while (true)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                ConsoleKey input = keyInfo.Key;

                if (input == ConsoleKey.Escape)
                    break;
                bool isCtrl = (keyInfo.Modifiers & ConsoleModifiers.Control) != 0;
                bool isShift = (keyInfo.Modifiers & ConsoleModifiers.Shift) != 0;

                switch (input)
                {
                    case ConsoleKey.Enter:
                        FocusActions[_currentFocus]?.Invoke();
                        TriggerRefresh();
                        break;

                    case ConsoleKey.Tab:
                        NextFocus();
                        break;

                    case ConsoleKey.F5:
                        TriggerRefresh();
                        break;

                    case ConsoleKey.Backspace:// 字符删除
                        if (_currentFocus == TabFocus.PlayerNameInput)
                        {
                            data.PlayerName = data.PlayerName[..^1];
                            TriggerRefresh();
                        }
                        else if (_currentFocus == TabFocus.SeekFolder)
                        {
                            Variable.Seekfolder = Variable.Seekfolder[..^1];
                            TriggerRefresh();
                        }
                        break;

                    default:
                        // 字母输入
                        if ((input >= ConsoleKey.A && input <= ConsoleKey.Z) || (input >= ConsoleKey.D0 && input <= ConsoleKey.D9))
                        {
                            // 更新数据模型
                            char c;
                            if (IsCapsLockOn)// ConsoleKey的字符部分的编码与ASCII的大写与数字部分相同
                                c = !isShift ? (char)input : Char.ToLowerInvariant((char)input);// 如果大写锁定则Shift切小写
                            else
                                c = isShift ? (char)input : Char.ToLowerInvariant((char)input); // 如果没有大写锁定则Shift切大写

                            // 根据当前焦点位置决定输入到哪个字段
                            if (_currentFocus == TabFocus.PlayerNameInput) // 玩家名称输入框
                            {
                                data.PlayerName += c;
                                TriggerRefresh();
                            }
                            else if (_currentFocus == TabFocus.SeekFolder)
                            {
                                Variable.Seekfolder += c;
                                TriggerRefresh();
                            }
                        }
                        // 方向键输入
                        if (input >= ConsoleKey.LeftArrow && input <= ConsoleKey.DownArrow)
                        {
                            if (_currentFocus == TabFocus.serversList)
                                switch (input)
                                {
                                    case ConsoleKey.LeftArrow:
                                        if (pages > 0)
                                            pages--;
                                        break;
                                    case ConsoleKey.RightArrow:
                                        if (pages < (int)Ceiling(data.Servers.Count / 5.0) - 1)
                                            pages++;
                                        break;
                                    case ConsoleKey.UpArrow:
                                        if (data.SelectedIndex > 0)
                                            data.SelectedIndex--;
                                        break;
                                    case ConsoleKey.DownArrow:
                                        if (data.SelectedIndex < Min(data.Servers.Count - (pages * 5), 5))
                                            data.SelectedIndex++;
                                        break;
                                }

                        }
                        break;
                }
            }
            stop_signal.Set();
            UIThread?.Join(3000);
        }

        private static void NextFocus()
        {
            int currentIndex = Array.IndexOf(TabOrder, _currentFocus);
            int nextIndex = (currentIndex + 1) % TabOrder.Length;
            _currentFocus = TabOrder[nextIndex];
            // 只要是用户操作，立即刷新
            TriggerRefresh();
        }


        // ----------------渲染线程---------------- //

        private static void TriggerRefresh()
        {
            // 取消当前的延迟等待，让渲染线程立即刷新
            _cts.Cancel();
            _cts = new CancellationTokenSource();
            refresh_signal.Set();
        }
        private static async void Process()
        {
            while (true)
            {
                // 渲染界面
                Render();

                // 等待停止信号或刷新信号
                int signaled = WaitHandle.WaitAny([stop_signal, refresh_signal],
                    data.IsTaskRunning ? 100 : 5000);

                if (signaled == 0)
                    break;
            }
        }

        private static void Render()
        {
            StringBuilder sb = new();
            sb.AppendLine(Language.Get("core.FullName"));
            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine($"{Language.Get("tui.uuid.playername").PadRightForDisplay(10)}:{(_currentFocus == TabFocus.PlayerNameInput ? "->" : "  ")}[{data.PlayerName.PadRightForDisplay(36)}]");
            sb.AppendLine($"{Language.Get("tui.uuid.uuid").PadRightForDisplay(10)}:{(_currentFocus == TabFocus.UUIDGen ? "->" : "  ")}[{(string.IsNullOrWhiteSpace(data.UUID)?Language.Get("tui.uuid.prompt").PadRightForDisplay(36) : data.UUID.PadRightForDisplay(36))}]");
            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine($"{Language.Get("tui.export.findserver")}");
            var servers = data.Servers.ToList();
            for (int i = 0, index; i < 5; i++)
            {
                index = pages * 5 + i;
                if (index + 1 > servers.Count)
                {
                    sb.AppendLine(((_currentFocus == TabFocus.serversList && data.SelectedIndex == i) ? "->[X]" : "  [X]"));
                    continue;
                }
                sb.AppendLine($"{((_currentFocus == TabFocus.serversList && data.SelectedIndex == i) ? "->" : "  ")}[{(servers[index].Value ? "*" : " ")}][{index + 1}]{servers[index].Key}");
            }
            sb.AppendLine(string.Format(Language.Get("tui.export.pagenumber"), pages, servers.Count / 5 + 1));// Example: 第1页 共3页 左/右方向键翻页，上/下方向键选择
            sb.AppendLine($"{(_currentFocus == TabFocus.Export ? "->" : "  ")}[{Language.Get("tui.export")}]             {(_currentFocus == TabFocus.Refresh ? "->" : "  ")}[{Language.Get("tui.refresh")}]");
            sb.AppendLine($"{Language.Get("tui.export.Progress")}{StrProgressBar(data.Progress, 100, 50)}{$"{data.Progress}%"}");
            sb.AppendLine($"{Language.Get("tui.ias.seekpath")}:{(_currentFocus == TabFocus.SeekFolder ? "->" : "  ")}{Variable.Seekfolder}");
            sb.AppendLine($"{data.StatusMessage}");
            sb.AppendLine($"{(_currentFocus == TabFocus.Exit ? "->" : "  ")}[{Language.Get("tui.exit")}]");

            string UI = sb.ToString();
            Console.Clear();
            Console.WriteLine(UI);
        }

        // --------------工具方法/属性-------------- //
        /// <summary>
        /// Caps Lock 是否开启
        /// </summary>
        public static bool IsCapsLockOn => (GetKeyState(0x14) & 1) != 0;

        public static string GetClipboardText()
        {
            try
            {
                return Clipboard.ContainsText() ? Clipboard.GetText() : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string StrProgressBar(int progress, int maximum, int width, char c = '=')
        {
            int fillCount = (int)(((double)progress / maximum) * (width - 2));
            return $"[{new string(c, fillCount).PadRightForDisplay(width - 2)}]";
        }
    }
}