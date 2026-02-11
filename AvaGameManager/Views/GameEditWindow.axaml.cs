using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System.IO;
using System.Text.RegularExpressions;
using AvaGameManager.ViewModels;
using AvaGameManager.ReadIcon;
using Microsoft.Extensions.DependencyInjection;

namespace AvaGameManager.Views
{
    public partial class GameEditWindow : Window
    {
        private readonly IIconExtractor _iconExtractor;

        public GameEditWindow()
        {
            InitializeComponent();
            // 获取图标提取服务
            _iconExtractor = App.ServiceProvider.GetRequiredService<IIconExtractor>();
        }

        /// <summary>
        /// 浏览游戏路径
        /// </summary>
        public async System.Threading.Tasks.Task BrowseGamePathAsync()
        {
            if (DataContext is GameEditViewModel viewModel)
            {
                var topLevel = GetTopLevel(this);
                if (topLevel != null)
                {
                    var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                    {
                        Title = "选择游戏可执行文件",
                        AllowMultiple = false,
                        FileTypeFilter = new[]
                        {
                            new FilePickerFileType("可执行文件") { Patterns = new[] { "*.exe" } },
                            new FilePickerFileType("所有文件") { Patterns = new[] { "*" } }
                        }
                    });

                    if (files.Count > 0)
                    {
                        string exePath = files[0].Path.LocalPath;
                        viewModel.EditingGame.Path = exePath;
                        
                        // 自动提取图标并设置游戏名称
                        viewModel.AutoExtractIconAndSetName(exePath);
                    }
                }
            }
        }

        /// <summary>
        /// 浏览图标路径
        /// </summary>
        public async System.Threading.Tasks.Task BrowseIconPathAsync()
        {
            if (DataContext is GameEditViewModel viewModel)
            {
                var topLevel = GetTopLevel(this);
                if (topLevel != null)
                {
                    var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                    {
                        Title = "选择游戏图标",
                        AllowMultiple = false,
                        FileTypeFilter = new[]
                        {
                            new FilePickerFileType("图片文件") 
                            { 
                                Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.ico", "*.bmp" } 
                            },
                            new FilePickerFileType("所有文件") { Patterns = new[] { "*" } }
                        }
                    });

                    if (files.Count > 0)
                    {
                        viewModel.EditingGame.IconPath = files[0].Path.LocalPath;
                    }
                }
            }
        }

        /// <summary>
        /// 保存游戏信息
        /// </summary>
        public bool SaveGame()
        {
            if (DataContext is GameEditViewModel viewModel)
            {
                // 验证必填字段
                if (string.IsNullOrWhiteSpace(viewModel.EditingGame.Name))
                {
                    MessageBox("请输入游戏名称");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(viewModel.EditingGame.Path))
                {
                    MessageBox("请输入游戏路径");
                    return false;
                }

                // 处理可能被双引号包裹的路径
                string cleanPath = CleanPath(viewModel.EditingGame.Path);
                string cleanIconPath = CleanPath(viewModel.EditingGame.IconPath);

                // 验证路径是否存在
                if (!File.Exists(cleanPath))
                {
                    MessageBox("游戏路径不存在，请检查路径是否正确");
                    return false;
                }

                // 更新ViewModel中的路径为清理后的路径
                viewModel.EditingGame.Path = cleanPath;
                viewModel.EditingGame.IconPath = cleanIconPath;

                return true;
            }
            return false;
        }

        /// <summary>
        /// 取消操作
        /// </summary>
        public void CancelOperation()
        {
            Close(false);
        }

        /// <summary>
        /// 清理路径字符串，移除首尾的双引号
        /// </summary>
        private string CleanPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return path;

            // 移除首尾的双引号
            string cleaned = path.Trim();
            if (cleaned.StartsWith("\"") && cleaned.EndsWith("\"") && cleaned.Length > 1)
            {
                cleaned = cleaned.Substring(1, cleaned.Length - 2);
            }
            
            return cleaned.Trim();
        }

        private async void MessageBox(string message)
        {
            var dialog = new Window
            {
                Title = "提示",
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel
            {
                Margin = new Avalonia.Thickness(20),
                Spacing = 15
            };

            stackPanel.Children.Add(new TextBlock
            {
                Text = message,
                TextWrapping = Avalonia.Media.TextWrapping.Wrap
            });

            var okButton = new Button
            {
                Content = "确定",
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Padding = new Avalonia.Thickness(20, 8)
            };

            okButton.Click += (s, e) => dialog.Close();
            stackPanel.Children.Add(okButton);

            dialog.Content = stackPanel;
            await dialog.ShowDialog(this);
        }
    }
}