using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Timers;
using Timer = System.Timers.Timer;
using AvaGameManager.Services;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia;
using Avalonia.Media;
using Avalonia.Controls.ApplicationLifetimes;
using System;

namespace AvaGameManager.ViewModels
{
    public partial class GameLaunchViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _gameName = string.Empty;

        [ObservableProperty]
        private string _gameIconPath = string.Empty;

        [ObservableProperty]
        private string _launchMessage = string.Empty;

        [ObservableProperty]
        private int _countdown = 3;

        [ObservableProperty]
        private bool _isLaunching = true;

        [ObservableProperty]
        private ObservableCollection<string> _backupFolders = new();

        private Timer? _timer;
        private HotkeyManager? _hotkeyManager;
        private string _savePath = string.Empty;
        private string _backupPath = string.Empty;

        public GameLaunchViewModel(string gameName, string gameIconPath = "", string savePath = "", string backupPath = "")
        {
            GameName = gameName;
            GameIconPath = gameIconPath;
            _savePath = savePath;
            _backupPath = backupPath;
            LaunchMessage = $"正在启动 {gameName}...";
            
            LoadBackupFolders();
            StartCountdown();
        }

        private void StartCountdown()
        {
            _timer = new Timer(1000); // 每秒触发一次
            _timer.Elapsed += OnTimerElapsed;
            _timer.AutoReset = true;
            _timer.Enabled = true;
        }

        private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            Countdown--;
            
            if (Countdown <= 0)
            {
                _timer?.Stop();
                _timer?.Dispose();
                LaunchMessage = $"{GameName} 已启动完成";
                IsLaunching = false;
                
                // 注册热键（如果有设置的话）
                RegisterHotkeys();
            }
            else
            {
                LaunchMessage = $"正在启动 {GameName}... ({Countdown})";
            }
        }

        private void RegisterHotkeys()
        {
            // 这里应该从MainWindowViewModel获取当前选中游戏的热键设置
            // 由于我们现在是在独立的窗口中，需要通过某种方式传递这些信息
            // 暂时使用示例热键
        }

        private void LoadBackupFolders()
        {
            BackupFolders.Clear();
            
            if (!string.IsNullOrEmpty(_backupPath) && Directory.Exists(_backupPath))
            {
                try
                {
                    var folders = Directory.GetDirectories(_backupPath)
                        .Select(Path.GetFileName)
                        .Where(name => !string.IsNullOrEmpty(name))
                        .OrderByDescending(name => name)
                        .Take(10); // 限制显示最近的10个备份
                    
                    foreach (var folder in folders)
                    {
                        BackupFolders.Add(folder ?? "");
                    }
                }
                catch (System.Exception ex)
                {
                    LaunchMessage = $"加载备份列表失败: {ex.Message}";
                }
            }
        }

        public void SetHotkeys(string saveShortcut, string loadShortcut)
        {
            if (_hotkeyManager == null)
            {
                _hotkeyManager = new HotkeyManager();
            }

            // 注册保存热键
            if (!string.IsNullOrEmpty(saveShortcut))
            {
                _hotkeyManager.RegisterHotkey(saveShortcut, async () => 
                {
                    LaunchMessage = $"正在保存 {GameName} 存档...";
                    await HotkeyManager.SaveGameFiles(_savePath, _backupPath);
                    LaunchMessage = $"{GameName} 存档保存完成";
                    // 保存后刷新备份列表
                    LoadBackupFolders();
                });
            }

            // 注册读取热键
            if (!string.IsNullOrEmpty(loadShortcut))
            {
                _hotkeyManager.RegisterHotkey(loadShortcut, async () => 
                {
                    LaunchMessage = $"正在读取 {GameName} 存档...";
                    await HotkeyManager.LoadGameFiles(_savePath, _backupPath);
                    LaunchMessage = $"{GameName} 存档读取完成";
                });
            }
        }

        [RelayCommand]
        private void OpenSaveDirectory()
        {
            if (!string.IsNullOrEmpty(_savePath) && Directory.Exists(_savePath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = _savePath,
                        UseShellExecute = true,
                        Verb = "open"
                    });
                }
                catch (System.Exception ex)
                {
                    LaunchMessage = $"打开存档目录失败: {ex.Message}";
                }
            }
            else
            {
                LaunchMessage = "存档路径不存在或未设置";
            }
        }

        [RelayCommand]
        private void OpenBackupDirectory()
        {
            if (!string.IsNullOrEmpty(_backupPath) && Directory.Exists(_backupPath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = _backupPath,
                        UseShellExecute = true,
                        Verb = "open"
                    });
                }
                catch (System.Exception ex)
                {
                    LaunchMessage = $"打开备份目录失败: {ex.Message}";
                }
            }
            else
            {
                LaunchMessage = "备份路径不存在或未设置";
            }
        }

        [RelayCommand]
        private async Task OverwriteBackup(string folderName)
        {
            if (string.IsNullOrEmpty(folderName) || string.IsNullOrEmpty(_savePath) || string.IsNullOrEmpty(_backupPath))
            {
                LaunchMessage = "无效的备份名称或路径";
                return;
            }

            try
            {
                string backupFolderPath = Path.Combine(_backupPath, folderName);
                
                if (!Directory.Exists(backupFolderPath))
                {
                    LaunchMessage = $"备份文件夹不存在: {folderName}";
                    return;
                }

                // 确认对话框
                var result = await ShowConfirmDialog($"确定要用 {folderName} 覆盖当前存档吗？这将替换现有的存档文件。");
                if (!result)
                    return;

                // 清空当前存档目录
                if (Directory.Exists(_savePath))
                {
                    Directory.Delete(_savePath, true);
                }
                
                Directory.CreateDirectory(_savePath);

                // 复制备份内容到存档目录
                CopyDirectory(backupFolderPath, _savePath);

                LaunchMessage = $"已用 {folderName} 覆盖当前存档";
                // 刷新列表以反映变化
                LoadBackupFolders();
            }
            catch (System.Exception ex)
            {
                LaunchMessage = $"覆盖存档失败: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task DeleteBackup(string folderName)
        {
            if (string.IsNullOrEmpty(folderName) || string.IsNullOrEmpty(_backupPath))
            {
                LaunchMessage = "无效的备份名称或路径";
                return;
            }

            try
            {
                string backupFolderPath = Path.Combine(_backupPath, folderName);
                
                if (!Directory.Exists(backupFolderPath))
                {
                    LaunchMessage = $"备份文件夹不存在: {folderName}";
                    return;
                }

                // 确认对话框
                var result = await ShowConfirmDialog($"确定要删除备份 {folderName} 吗？此操作不可撤销。");
                if (!result)
                    return;

                // 删除备份文件夹
                Directory.Delete(backupFolderPath, true);
                
                // 从列表中移除
                BackupFolders.Remove(folderName);
                
                LaunchMessage = $"已删除备份: {folderName}";
            }
            catch (System.Exception ex)
            {
                LaunchMessage = $"删除备份失败: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task RenameBackup(string oldFolderName)
        {
            if (string.IsNullOrEmpty(oldFolderName) || string.IsNullOrEmpty(_backupPath))
            {
                LaunchMessage = "无效的备份名称或路径";
                return;
            }

            try
            {
                string oldFolderPath = Path.Combine(_backupPath, oldFolderName);
                
                if (!Directory.Exists(oldFolderPath))
                {
                    LaunchMessage = $"备份文件夹不存在: {oldFolderName}";
                    return;
                }

                // 显示重命名对话框
                var newFolderName = await ShowRenameDialog(oldFolderName);
                if (string.IsNullOrEmpty(newFolderName) || newFolderName == oldFolderName)
                    return;

                // 验证新名称是否合法
                if (newFolderName.Any(c => Path.GetInvalidFileNameChars().Contains(c)))
                {
                    LaunchMessage = "文件夹名称包含非法字符";
                    return;
                }

                string newFolderPath = Path.Combine(_backupPath, newFolderName);
                
                // 检查目标文件夹是否已存在
                if (Directory.Exists(newFolderPath))
                {
                    var overwriteResult = await ShowConfirmDialog($"文件夹 '{newFolderName}' 已存在，是否要覆盖？");
                    if (!overwriteResult)
                        return;
                    
                    // 删除已存在的文件夹
                    Directory.Delete(newFolderPath, true);
                }

                // 重命名文件夹
                Directory.Move(oldFolderPath, newFolderPath);
                
                // 更新列表
                var index = BackupFolders.IndexOf(oldFolderName);
                if (index >= 0)
                {
                    BackupFolders[index] = newFolderName;
                }
                
                LaunchMessage = $"已将备份 '{oldFolderName}' 重命名为 '{newFolderName}'";
            }
            catch (System.Exception ex)
            {
                LaunchMessage = $"重命名备份失败: {ex.Message}";
            }
        }

        [RelayCommand]
        private void RefreshBackupList()
        {
            LoadBackupFolders();
            LaunchMessage = "备份列表已刷新";
        }

        /// <summary>
        /// 显示确认对话框（辅助方法）
        /// </summary>
        private async Task<bool> ShowConfirmDialog(string message)
        {
            var dialog = new Window
            {
                Title = "确认",
                Width = 350,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Topmost = true  // 设置为置顶窗口
            };

            // 尝试获取GameLaunchWindow作为父窗口
            var parentWindow = GetGameLaunchWindow();
            if (parentWindow == null)
            {
                // 如果获取不到GameLaunchWindow，则使用主窗口
                parentWindow = Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
                    ? desktop.MainWindow
                    : null;
            }
            
            var stackPanel = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 15
            };

            stackPanel.Children.Add(new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap
            });

            var buttonPanel = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                Spacing = 10,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
            };

            var result = false;
            var yesButton = new Button
            {
                Content = "确定",
                Background = new SolidColorBrush(Color.Parse("#0078D4")),
                Foreground = new SolidColorBrush(Colors.White),
                Padding = new Thickness(20, 8),
                Width = 80
            };
            yesButton.Click += (s, e) => { result = true; dialog.Close(); };

            var noButton = new Button
            {
                Content = "取消",
                Background = new SolidColorBrush(Colors.White),
                Foreground = new SolidColorBrush(Color.Parse("#333333")),
                BorderBrush = new SolidColorBrush(Color.Parse("#CCCCCC")),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(20, 8),
                Width = 80
            };
            noButton.Click += (s, e) => dialog.Close();

            buttonPanel.Children.Add(noButton);
            buttonPanel.Children.Add(yesButton);
            stackPanel.Children.Add(buttonPanel);

            dialog.Content = stackPanel;
            
            if (parentWindow != null)
            {
                await dialog.ShowDialog(parentWindow);
            }
            else
            {
                dialog.Show();
                // 等待用户操作
                var tcs = new TaskCompletionSource<bool>();
                dialog.Closed += (s, e) => tcs.SetResult(result);
                await tcs.Task;
            }
            
            return result;
        }

        /// <summary>
        /// 显示重命名对话框（辅助方法）
        /// </summary>
        private async Task<string?> ShowRenameDialog(string currentName)
        {
            var dialog = new Window
            {
                Title = "重命名备份",
                Width = 350,
                Height = 180,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Topmost = true
            };

            var parentWindow = GetGameLaunchWindow();
            if (parentWindow == null)
            {
                parentWindow = Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
                    ? desktop.MainWindow
                    : null;
            }

            var stackPanel = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 15
            };

            stackPanel.Children.Add(new TextBlock
            {
                Text = "请输入新的文件夹名称:",
                FontSize = 14,
                FontWeight = FontWeight.Bold
            });

            var textBox = new TextBox
            {
                Text = currentName,
                Watermark = "输入新名称",
                Padding = new Thickness(10, 8)
            };

            stackPanel.Children.Add(textBox);

            var buttonPanel = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                Spacing = 10,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
            };

            string? result = null;
            var okButton = new Button
            {
                Content = "确定",
                Background = new SolidColorBrush(Color.Parse("#0078D4")),
                Foreground = new SolidColorBrush(Colors.White),
                Padding = new Thickness(20, 8),
                Width = 80
            };
            okButton.Click += (s, e) => { result = textBox.Text; dialog.Close(); };

            var cancelButton = new Button
            {
                Content = "取消",
                Background = new SolidColorBrush(Colors.White),
                Foreground = new SolidColorBrush(Color.Parse("#333333")),
                BorderBrush = new SolidColorBrush(Color.Parse("#CCCCCC")),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(20, 8),
                Width = 80
            };
            cancelButton.Click += (s, e) => dialog.Close();

            buttonPanel.Children.Add(cancelButton);
            buttonPanel.Children.Add(okButton);
            stackPanel.Children.Add(buttonPanel);

            dialog.Content = stackPanel;
            
            if (parentWindow != null)
            {
                await dialog.ShowDialog(parentWindow);
            }
            else
            {
                dialog.Show();
                var tcs = new TaskCompletionSource<string?>();
                dialog.Closed += (s, e) => tcs.SetResult(result);
                await tcs.Task;
            }
            
            return result;
        }

        /// <summary>
        /// 获取GameLaunchWindow实例（辅助方法）
        /// </summary>
        private Window? GetGameLaunchWindow()
        {
            // 通过ApplicationLifetime获取所有窗口
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // 查找GameLaunchWindow实例
                foreach (var window in desktop.Windows)
                {
                    if (window is Views.GameLaunchWindow)
                    {
                        return window;
                    }
                }
            }
            return null;
        }

        private static void CopyDirectory(string sourceDir, string targetDir)
        {
            Directory.CreateDirectory(targetDir);

            // 复制所有文件
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetDir, fileName);
                File.Copy(file, destFile, true);
            }

            // 递归复制子目录
            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string dirName = Path.GetFileName(subDir);
                string destSubDir = Path.Combine(targetDir, dirName);
                CopyDirectory(subDir, destSubDir);
            }
        }

        public void CloseWindow()
        {
            _timer?.Stop();
            _timer?.Dispose();
            _hotkeyManager?.Dispose();
        }
    }
}