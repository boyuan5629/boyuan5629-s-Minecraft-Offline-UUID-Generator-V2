using BMOUG2.Core;
using Boyuan5629_codebase.Base;
using Boyuan5629_codebase.Base.Concurrency;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace BMOUG2.GUI
{
    public partial class MainW : Form
    {
        private TaskQueue _taskQueue { init; get; }

        public MainW()
        {
            InitializeComponent();

            _taskQueue = new TaskQueue(new TaskQueueOptions
            {
                ContinueOnFailure = true,
                EnableErrorLogging = true,
                ShutdownTimeoutSeconds = 5
            });

            _taskQueue.TaskFailed += (s, e) =>
            {
                Core.Variable.Log.Add($"任务 #{e.TaskSequenceNumber} 失败: {e.Exception.Message}",
                    Boyuan5629_codebase.Base.Log_Builder.Level.Error);
            };

            // 初始化语言下拉框
            InitializeLanguageSelector();

            // 刷新界面文本
            RefreshText();

            SeekPathInput.Text = Core.Variable.Seekfolder;
        }

        /// <summary>
        /// 初始化语言选择下拉框
        /// </summary>
        private void InitializeLanguageSelector()
        {
            LanguageSelector.Items.Clear();
            // 从 Languages 文件夹动态读取可用的语言文件
            string langDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Languages");
            if (Directory.Exists(langDir))
            {
                foreach (var file in Directory.GetFiles(langDir, "*.json"))
                {
                    string langCode = Path.GetFileNameWithoutExtension(file);
                    LanguageSelector.Items.Add(langCode);
                }
            }
            // 如果没有找到任何语言文件，添加默认
            if (LanguageSelector.Items.Count == 0)
            {
                LanguageSelector.Items.Add("Default");
            }
            // 选中当前语言
            string currentLang = Core.Language.UsingLanguage;
            if (LanguageSelector.Items.Contains(currentLang))
                LanguageSelector.SelectedItem = currentLang;
            else
                LanguageSelector.SelectedItem = LanguageSelector.Items[0];
        }

        /// <summary>
        /// 刷新所有界面文本（同步版本）
        /// </summary>
        public void RefreshText()
        {
            // 刷新窗体标题
            this.Text = Core.Language.Get(this.Text);
            // 刷新控件文本
            RefreshControlText(this);
        }

        /// <summary>
        /// 刷新所有界面文本（异步版本，用于语言切换等场景）
        /// </summary>
        public async Task RefreshTextAsync()
        {
            // UI 更新必须在主线程，不能放到 Task.Run 里
            // 这里直接调用同步版本，如果将来有耗时操作再改为真正的异步
            RefreshText();
            await Task.CompletedTask;
        }

        /// <summary>
        /// 递归刷新控件及其子控件的文本
        /// </summary>
        private static void RefreshControlText(Control parent)
        {
            foreach (Control cont in parent.Controls)
            {
                // 处理 TextBox 的 PlaceholderText
                if (cont is TextBox textBox && !string.IsNullOrEmpty(textBox.PlaceholderText))
                {
                    // 如果 PlaceholderText 以 "gui." 开头，说明是需要翻译的键
                    if (textBox.PlaceholderText.StartsWith("gui."))
                    {
                        cont.Tag = textBox.PlaceholderText; // 保存原始键值到 Tag
                        textBox.PlaceholderText = Core.Language.Get(textBox.PlaceholderText);
                    }
                    else if(cont.Tag is string originalKey && originalKey.StartsWith("gui."))
                    {
                        // 如果 PlaceholderText 已经被翻译过，使用 Tag 中保存的原始键值重新翻译
                        textBox.PlaceholderText = Core.Language.Get(originalKey);
                    }
                }

                // 处理 ComboBox：只翻译 Label，不翻译 Items（Items 是语言代码本身）
                if (cont is ComboBox)
                {
                    // ComboBox 的 Text 可能被用于显示当前选中的值，不需要翻译
                    // 但如果 ComboBox 有 Label 关联，Label 会单独处理
                    continue;
                }

                // 处理普通控件的 Text（Label, Button, CheckedListBox 等）
                if (!string.IsNullOrEmpty(cont.Text))
                {
                    // 如果 Text 以 "gui." 开头，说明是需要翻译的键
                    if (cont.Text.StartsWith("gui."))
                    {
                        cont.Tag = cont.Text; // 保存原始键值到 Tag
                        cont.Text = Core.Language.Get(cont.Text);
                    }
                    else if (cont.Tag is string originalKey && originalKey.StartsWith("gui."))
                    {
                        // 如果 Text 已经被翻译过，使用 Tag 中保存的原始键值重新翻译
                        cont.Text = Core.Language.Get(originalKey);
                    }
                    // 否则保持原样（可能已经是翻译后的文本，或者是数据内容）
                }

                // 递归遍历子控件
                if (cont.HasChildren)
                    RefreshControlText(cont);
            }
        }

        /// <summary>
        /// 语言选择变更事件
        /// </summary>
        private async void LanguageSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LanguageSelector.SelectedItem == null) return;

            string? langCode = LanguageSelector.SelectedItem.ToString();
            if (string.IsNullOrEmpty(langCode)) return;

            // 加载语言
            Core.Language.Load(langCode);

            // 刷新界面
            await RefreshTextAsync();
        }

        /// <summary>
        /// 浏览搜索路径按钮点击事件
        /// </summary>
        private void BrowseSeekPath_Click(object sender, EventArgs e)
        {
            SeekFolderBrowserDialog.SelectedPath = Path.GetFullPath(SeekPathInput.Text);

            if (SeekFolderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                SeekPathInput.Text = Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, SeekFolderBrowserDialog.SelectedPath);
                // 保存到 Variable
                Core.Variable.Seekfolder = SeekFolderBrowserDialog.SelectedPath;
            }
        }

        /// <summary>
        /// 刷新服务器列表按钮点击事件
        /// </summary>
        private async void RefreshB_Click(object sender, EventArgs e)
        {
            // 禁用按钮，防止重复点击
            RefreshB.Enabled = false;
            AvailableServerWhitelistFile.Items.Clear();

            // 进入"搜索中"状态
            ExportProgressB.Style = ProgressBarStyle.Marquee;
            ExportProgressN.Text = Core.Language.Get("gui.status.searching");

            try
            {
                // 入队搜索任务
                await _taskQueue.EnqueueAsync(async (ct) =>
                {
                    var servers = new List<string>();
                    string rootDirectory = Path.GetFullPath(SeekPathInput.Text);

                    if (!Directory.Exists(rootDirectory))
                    {
                        throw new DirectoryNotFoundException("Invalid seek path");
                    }

                    foreach (string dir in Directory.EnumerateDirectories(rootDirectory, "*", SearchOption.TopDirectoryOnly))
                    {
                        string whiteListPath = Path.Combine(dir, "whitelist.json");
                        if (File.Exists(whiteListPath))
                        {
                            string displayPath = Path.GetRelativePath(rootDirectory, dir);
                            servers.Add(displayPath);
                        }
                    }

                    // 回到 UI 线程更新列表
                    this.Invoke(() =>
                    {
                        foreach (var server in servers)
                        {
                            AvailableServerWhitelistFile.Items.Add(server);
                        }
                        string statusText = string.Format(Core.Language.Get("gui.status.found_servers"), servers.Count);
                        SeekInfo.Text = statusText;
                        ExportProgressN.Text = statusText;
                    });
                });
            }
            catch (DirectoryNotFoundException)
            {
                MessageBox.Show(Core.Language.Get("gui.error.invalid_seek_path"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExportProgressN.Text = Core.Language.Get("gui.status.ready");
            }
            catch (Exception ex)
            {
                Core.Variable.Log.Add($"刷新服务器列表失败: {ex.Message}", Boyuan5629_codebase.Base.Log_Builder.Level.Error);
                MessageBox.Show($"刷新失败: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExportProgressN.Text = Core.Language.Get("gui.status.ready");
            }
            finally
            {
                ExportProgressB.Style = ProgressBarStyle.Blocks;
                ExportProgressB.Value = 0;
                RefreshB.Enabled = true;
            }
        }

        /// <summary>
        /// 生成 UUID 按钮点击事件
        /// </summary>
        private void Generate_Click(object sender, EventArgs e)
        {
            string playerName = PlayerNameInput.Text.Trim();

            // 检查玩家名是否有效（字母、数字、下划线，且以字母或下划线开头）
            if (string.IsNullOrWhiteSpace(playerName) ||
                !Regex.IsMatch(playerName, @"^[A-Za-z_][A-Za-z0-9_]+$"))
            {
                MessageBox.Show(Core.Language.Get("gui.error.invalid_player_name"),
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                return;
            }

            PlayerUUIDOutput.Text = Core.GenerateUUID.GenerateOfflineUUID(playerName);
        }

        /// <summary>
        /// 导出到选中服务器按钮点击事件
        /// </summary>
        private async void ExportSelected_Click(object sender, EventArgs e)
        {
            var selectedItems = AvailableServerWhitelistFile.CheckedItems;
            if (selectedItems.Count == 0)
            {
                MessageBox.Show(Core.Language.Get("gui.error.no_server_selected"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(PlayerUUIDOutput.Text))
            {
                MessageBox.Show(Core.Language.Get("gui.error.no_uuid_generated"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(PlayerNameInput.Text))
            {
                MessageBox.Show(Core.Language.Get("gui.error.no_player_name"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ExportSelected.Enabled = false;
            ExportProgressB.Style = ProgressBarStyle.Blocks;
            ExportProgressB.Maximum = selectedItems.Count;
            ExportProgressB.Value = 0;
            ExportProgressN.Text = Core.Language.Get("gui.status.exporting");

            try
            {
                // 入队导出任务
                await _taskQueue.EnqueueAsync(async (ct) =>
                {
                    int completed = 0, success = 0;
                    string rootDirectory = Path.GetFullPath(SeekPathInput.Text);

                    foreach (string serverPath in selectedItems)
                    {
                        // 检查取消
                        ct.ThrowIfCancellationRequested();

                        string fullPath = Path.Combine(rootDirectory, serverPath, "whitelist.json");
                        try
                        {
                            Core.Write_to_whitelist.AddToWhitelist(fullPath, PlayerNameInput.Text, PlayerUUIDOutput.Text);
                            success++;
                        }
                        catch (Exception ex)
                        {
                            Core.Variable.Log.Add($"导出到 {serverPath} 失败: {ex.Message}",
                                Boyuan5629_codebase.Base.Log_Builder.Level.Warning);
                        }

                        completed++;
                        // 回到 UI 线程更新进度
                        this.Invoke(() =>
                        {
                            ExportProgressB.Value = Math.Min(completed, ExportProgressB.Maximum);
                            ExportProgressN.Text = $"{completed}/{selectedItems.Count}";
                        });

                        // 模拟延迟，避免 UI 更新太快看不到进度
                        await Task.Delay(50, ct);
                    }

                    // 完成状态
                    this.Invoke(() =>
                    {
                        string finalStatus = string.Format(Core.Language.Get("gui.status.export_completed"),
                            success, selectedItems.Count);
                        ExportProgressN.Text = finalStatus;
                        SeekInfo.Text = finalStatus;
                        MessageBox.Show(finalStatus, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    });
                });
            }
            catch (Exception ex)
            {
                Core.Variable.Log.Add($"导出过程异常: {ex.Message}", Boyuan5629_codebase.Base.Log_Builder.Level.Error);
                MessageBox.Show($"导出失败: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ExportProgressB.Value = 0;
                ExportSelected.Enabled = true;
            }
        }

        /// <summary>
        /// 打开日志窗口按钮点击事件
        /// </summary>
        private void OpenLogs_Click(object sender, EventArgs e)
        {
            string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            if (!Directory.Exists(logFilePath))
            {
                Directory.CreateDirectory(logFilePath);
            }

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = logFilePath,
                UseShellExecute = true
            };
            Process.Start(psi);
        }

        private void SeekPathInput_TextChanged(object sender, EventArgs e)
        {
            Core.Variable.Seekfolder = SeekPathInput.Text;
        }

        private void MainW_FormClosing(object sender, FormClosingEventArgs e)
        {
            _taskQueue.Dispose();
        }
    }
}