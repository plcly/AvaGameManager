using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace AvaGameManager.ViewModels
{
    public partial class GameItem : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _name = "";

        [ObservableProperty]
        private string _path = "";

        [ObservableProperty]
        private string _iconPath = "";

        [ObservableProperty]
        private string _savePath = "";  // 存档路径

        [ObservableProperty]
        private string _backupPath = "";  // 备份路径

        [ObservableProperty]
        private string _saveShortcut = "";

        [ObservableProperty]
        private string _loadShortcut = "";

        [ObservableProperty]
        private bool _isInstalled = false;

        [ObservableProperty]
        private DateTime? _lastPlayed;

        public string InstallStatus => IsInstalled ? "已安装" : "未安装";
        
        // 计算属性，用于绑定可见性
        public bool HasIcon => !string.IsNullOrEmpty(IconPath);
        public bool HasNoIcon => string.IsNullOrEmpty(IconPath);
        
        // 按照微软官方文档使用带oldValue和newValue参数的OnChanged方法
        partial void OnNameChanged(string? oldValue, string newValue)
        {
            System.Diagnostics.Debug.WriteLine($"Name changed from '{oldValue}' to '{newValue}'");
        }
        
        partial void OnPathChanged(string? oldValue, string newValue)
        {
            System.Diagnostics.Debug.WriteLine($"Path changed from '{oldValue}' to '{newValue}'");
        }
        
        partial void OnSavePathChanged(string? oldValue, string newValue)
        {
            System.Diagnostics.Debug.WriteLine($"SavePath changed from '{oldValue}' to '{newValue}'");
        }
        
        partial void OnBackupPathChanged(string? oldValue, string newValue)
        {
            System.Diagnostics.Debug.WriteLine($"BackupPath changed from '{oldValue}' to '{newValue}'");
        }
        
        // 重写IconPath属性变更通知
        partial void OnIconPathChanged(string value)
        {
            System.Diagnostics.Debug.WriteLine($"IconPath changed to: {value}");
            System.Diagnostics.Debug.WriteLine($"HasIcon: {HasIcon}, HasNoIcon: {HasNoIcon}");
        }
    }
}