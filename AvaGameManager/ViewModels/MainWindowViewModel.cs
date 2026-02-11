using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using AvaGameManager.ReadIcon;
using AvaGameManager.Service.Entities;
using AvaGameManager.Service.Services;
using AvaGameManager.Views;
using AvaGameManager.ViewModels;

namespace AvaGameManager.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly IGameService _gameService;
        private readonly IIconExtractor _iconExtractor;

        [ObservableProperty]
        private ObservableCollection<GameItem> _games = new();

        [ObservableProperty]
        private GameItem? _selectedGame;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private int _totalGames;

        [ObservableProperty]
        private string _status = "就绪";

        [ObservableProperty]
        private int _installedGames;

        public ICommand AddGameCommand { get; }
        public ICommand EditGameCommand { get; }
        public ICommand DeleteGameCommand { get; }
        public ICommand RefreshGamesCommand { get; }

        public MainWindowViewModel(IGameService gameService, IIconExtractor iconExtractor)
        {
            _gameService = gameService;
            _iconExtractor = iconExtractor;
            
            AddGameCommand = new RelayCommand(AddGame);
            EditGameCommand = new RelayCommand<GameItem>(EditGame);
            DeleteGameCommand = new RelayCommand<GameItem>(DeleteGame);
            RefreshGamesCommand = new RelayCommand(RefreshGames);
            
            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            try
            {
                Status = "正在初始化数据库...";
                
                // 初始化默认数据
                await _gameService.InitializeDefaultDataAsync();
                
                // 加载游戏数据
                await LoadGamesAsync();
                
                Status = "应用程序已就绪";
            }
            catch (Exception ex)
            {
                Status = $"初始化失败: {ex.Message}";
            }
        }

        private async Task LoadGamesAsync()
        {
            try
            {
                Status = "正在加载游戏列表...";
                var games = await _gameService.GetAllGamesAsync();
                Games.Clear();
                
                foreach (var game in games)
                {
                    var gameItem = new GameItem
                    {
                        Id = game.Id,
                        Name = game.Name,
                        Path = game.Path,
                        IconPath = game.IconPath,
                        SavePath = game.SavePath,
                        BackupPath = game.BackupPath,
                        SaveShortcut = game.SaveShortcut,
                        LoadShortcut = game.LoadShortcut,
                        LastPlayed = game.UpdatedAt
                    };
                    
                    Games.Add(gameItem);
                }
                
                TotalGames = Games.Count;
                InstalledGames = Games.Count;
                Status = $"已加载 {TotalGames} 个游戏";
                
                if (Games.Any() && SelectedGame == null)
                {
                    SelectedGame = Games.First();
                }
            }
            catch (Exception ex)
            {
                Status = $"加载失败: {ex.Message}";
                Debug.WriteLine($"加载游戏列表失败: {ex.Message}");
            }
        }

        private void AddGame()
        {
            // TODO: 实现添加游戏功能
            Status = "添加游戏功能尚未实现";
        }

        private void EditGame(GameItem? game)
        {
            // TODO: 实现编辑游戏功能
            if (game != null)
            {
                Status = $"编辑游戏 {game.Name} 功能尚未实现";
            }
        }

        private void DeleteGame(GameItem? game)
        {
            // TODO: 实现删除游戏功能
            if (game != null)
            {
                Status = $"删除游戏 {game.Name} 功能尚未实现";
            }
        }

        private void RefreshGames()
        {
            // TODO: 实现刷新游戏列表功能
            Status = "刷新游戏列表功能尚未实现";
        }

        /// <summary>
        /// 启动游戏
        /// </summary>
        [RelayCommand]
        public async Task LaunchGame(GameItem game)
        {
            try
            {
                Status = $"正在启动 {game.Name}...";
                
                // 显示启动窗口，传递游戏名称、图标路径、存档路径和备份路径
                var launchViewModel = new GameLaunchViewModel(
                    game.Name, 
                    game.IconPath ?? "",
                    game.SavePath ?? "", 
                    game.BackupPath ?? "");
                var launchWindow = new GameLaunchWindow(launchViewModel);
                launchWindow.Show();

                string cleanPath = CleanPathForLaunch(game.Path);
                
                if (!File.Exists(cleanPath))
                {
                    Status = $"游戏路径不存在: {cleanPath}";
                    launchWindow.Close(); // 关闭启动窗口
                    return;
                }

                // 更新最后游玩时间
                game.LastPlayed = DateTime.Now;
                
                // 先从数据库获取现有实体，然后更新它
                var existingEntity = await _gameService.GetGameByIdAsync(game.Id);
                if (existingEntity != null)
                {
                    // 只更新需要变更的字段
                    existingEntity.UpdatedAt = game.LastPlayed ?? DateTime.Now;
                    
                    await _gameService.UpdateGameAsync(existingEntity);
                }

                // 启动游戏进程
                var processInfo = new ProcessStartInfo
                {
                    FileName = cleanPath,
                    WorkingDirectory = Path.GetDirectoryName(cleanPath) ?? "",
                    UseShellExecute = true
                };

                using (var process = Process.Start(processInfo))
                {
                    if (process != null)
                    {
                        Status = $"已启动 {game.Name}";
                        
                        // 设置热键（延迟一点确保游戏窗口已创建）
                        await Task.Delay(2000);
                        if (!string.IsNullOrEmpty(game.SaveShortcut) || !string.IsNullOrEmpty(game.LoadShortcut))
                        {
                            launchViewModel.SetHotkeys(game.SaveShortcut ?? "", game.LoadShortcut ?? "");
                            Status = $"已为 {game.Name} 注册热键: 保存[{game.SaveShortcut}] 读取[{game.LoadShortcut}]";
                        }
                    }
                    else
                    {
                        Status = $"启动 {game.Name} 失败";
                        launchWindow.Close(); // 关闭启动窗口
                    }
                }
            }
            catch (Exception ex)
            {
                Status = $"启动游戏失败: {ex.Message}";
            }
        }

        private string CleanPathForLaunch(string path)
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

        private Window GetMainWindow()
        {
            if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                return desktop.MainWindow ?? throw new InvalidOperationException("主窗口未找到");
            }
            throw new InvalidOperationException("无法获取主窗口");
        }
    }
}