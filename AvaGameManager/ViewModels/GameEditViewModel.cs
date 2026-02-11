using CommunityToolkit.Mvvm.ComponentModel;
using AvaGameManager.ReadIcon;
using System.IO;
using System.Windows.Input;
using AvaGameManager.Views;
using System.ComponentModel;

namespace AvaGameManager.ViewModels
{
    public partial class GameEditViewModel : ObservableObject
    {
        // 用于监听 EditingGame 内部属性变化以刷新 CanSave
        private PropertyChangedEventHandler? _editingGamePropertyChangedHandler;

        private readonly IIconExtractor? _iconExtractor;
        private GameEditWindow? _window;

        [ObservableProperty]
        private string _windowTitle = "";

        [ObservableProperty]
        private GameItem _editingGame = new();

        // 实现EditingGame属性的OnChanged方法
        // 要和 CommunityToolkit.Mvvm 源生成器生成的方法签名完全匹配（非可空类型），
        // 否则此 partial 方法不会被调用。
        partial void OnEditingGameChanged(GameItem? oldValue, GameItem newValue)
        {
            System.Diagnostics.Debug.WriteLine($"EditingGame changed from '{oldValue?.Name}' to '{newValue.Name}'");

            // 取消订阅旧实例的属性变化
            if (oldValue is INotifyPropertyChanged oldNotify && _editingGamePropertyChangedHandler != null)
            {
                oldNotify.PropertyChanged -= _editingGamePropertyChangedHandler;
                _editingGamePropertyChangedHandler = null;
            }

            // 订阅新实例的属性变化，以便在内部属性改变时刷新 CanSave
            if (newValue is INotifyPropertyChanged newNotify)
            {
                _editingGamePropertyChangedHandler = (s, e) =>
                {
                    if (e.PropertyName == nameof(GameItem.Name) || e.PropertyName == nameof(GameItem.Path) || string.IsNullOrEmpty(e.PropertyName))
                    {
                        OnPropertyChanged(nameof(CanSave));
                        try { SaveCommand.NotifyCanExecuteChanged(); } catch { }
                    }
                };

                newNotify.PropertyChanged += _editingGamePropertyChangedHandler;
            }

            // 强制触发一次CanSave评估
            OnPropertyChanged(nameof(CanSave));
        }

        public GameEditViewModel(IIconExtractor iconExtractor)
        {
            System.Diagnostics.Debug.WriteLine("GameEditViewModel 构造函数1被调用");
            _iconExtractor = iconExtractor;
            WindowTitle = "添加游戏";
            EditingGame = new GameItem();
            SubscribeToEditingGame(EditingGame);
        }

        public GameEditViewModel(GameItem game, bool isEditMode = false)
        {
            System.Diagnostics.Debug.WriteLine($"GameEditViewModel 构造函数2被调用，isEditMode={isEditMode}");
            // 注意：这里需要传入IIconExtractor，但在当前调用方式下可能需要调整
            // 暂时使用默认构造避免编译错误
            WindowTitle = "添加游戏";
            EditingGame = new GameItem();
            SubscribeToEditingGame(EditingGame);
        }

        public GameEditViewModel(GameItem game, bool isEditMode, IIconExtractor iconExtractor)
        {
            System.Diagnostics.Debug.WriteLine($"GameEditViewModel 构造函数3被调用，isEditMode={isEditMode}");
            _iconExtractor = iconExtractor;
            
            if (isEditMode)
            {
                WindowTitle = "编辑游戏";
                // 创建副本以避免直接修改原对象
                EditingGame = new GameItem
                {
                    Id = game.Id,
                    Name = game.Name,
                    Path = game.Path,
                    IconPath = game.IconPath,
                    BackupPath = game.BackupPath,
                    SavePath = game.SavePath,
                    SaveShortcut = game.SaveShortcut,
                    LoadShortcut = game.LoadShortcut,
                    IsInstalled = game.IsInstalled
                };
            }
            else
            {
                WindowTitle = "添加游戏";
                EditingGame = new GameItem
                {
                    Name = "",
                    Path = "",
                    IconPath = "",
                    BackupPath = "",
                    SavePath = "",
                    SaveShortcut = "",
                    LoadShortcut = "",
                    IsInstalled = true
                };
                SubscribeToEditingGame(EditingGame);
            }
        }

        private void SubscribeToEditingGame(GameItem item)
        {
            // 取消旧订阅
            if (_editingGamePropertyChangedHandler != null && _editingGame is INotifyPropertyChanged oldNotify)
            {
                oldNotify.PropertyChanged -= _editingGamePropertyChangedHandler;
                _editingGamePropertyChangedHandler = null;
            }

            if (item is INotifyPropertyChanged notify)
            {
                _editingGamePropertyChangedHandler = (s, e) =>
                {
                    if (e.PropertyName == nameof(GameItem.Name) || e.PropertyName == nameof(GameItem.Path) || string.IsNullOrEmpty(e.PropertyName))
                    {
                        OnPropertyChanged(nameof(CanSave));
                        try { SaveCommand.NotifyCanExecuteChanged(); } catch { }
                    }
                };
                notify.PropertyChanged += _editingGamePropertyChangedHandler;
            }
        }

        /// <summary>
        /// 设置关联的窗口实例
        /// </summary>
        public void SetWindow(GameEditWindow window)
        {
            _window = window;
        }

        /// <summary>
        /// 手动触发 CanSave 状态刷新（用于外部在修改 EditingGame 子属性后调用）
        /// </summary>
        public void NotifyCanSaveChanged()
        {
            OnPropertyChanged(nameof(CanSave));
            try
            {
                SaveCommand.NotifyCanExecuteChanged();
            }
            catch
            {
                // 忽略：生成器未生成时不会抛出可操作异常
            }
        }

        /// <summary>
        /// 自动提取游戏图标并设置游戏名称
        /// </summary>
        /// <param name="exePath">游戏exe文件路径</param>
        public void AutoExtractIconAndSetName(string exePath)
        {
            if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath) || _iconExtractor == null)
                return;

            try
            {
                // 如果游戏名称为空，使用exe文件名
                if (string.IsNullOrWhiteSpace(EditingGame.Name))
                {
                    string fileName = Path.GetFileNameWithoutExtension(exePath);
                    EditingGame.Name = fileName;
                }

                // 提取图标
                string? iconPath = _iconExtractor.ExtractAndSaveIcon(exePath, EditingGame.Name);
                if (!string.IsNullOrEmpty(iconPath))
                {
                    EditingGame.IconPath = iconPath;
                }
                
                // 通知 CanSave 状态可能已改变，刷新命令可执行状态
                OnPropertyChanged(nameof(CanSave));
                try
                {
                    // SaveCommand 由 [RelayCommand] 源生成器生成，调用以刷新 CanExecute
                    SaveCommand.NotifyCanExecuteChanged();
                }
                catch
                {
                    // 如果生成器尚未创建 SaveCommand（极少见），静默忽略
                }
            }
            catch (System.Exception ex)
            {
                // 图标提取失败时静默处理，不影响主流程
                System.Diagnostics.Debug.WriteLine($"图标提取失败: {ex.Message}");
            }
        }

        #region Commands

        [CommunityToolkit.Mvvm.Input.RelayCommand]
        private async System.Threading.Tasks.Task BrowsePathAsync()
        {
            if (_window != null)
                await _window.BrowseGamePathAsync();
        }
        
        [CommunityToolkit.Mvvm.Input.RelayCommand]
        private async System.Threading.Tasks.Task BrowseIconAsync()
        {
            if (_window != null)
                await _window.BrowseIconPathAsync();
        }
        
        [CommunityToolkit.Mvvm.Input.RelayCommand(CanExecute = nameof(CanSave))]
        private void Save()
        {
            if (_window != null && _window.SaveGame())
            {
                _window.Close(true);
            }
        }
        
        [CommunityToolkit.Mvvm.Input.RelayCommand]
        private void Cancel()
        {
            if (_window != null)
                _window.CancelOperation();
        }

        #endregion

        #region Command Validation Methods

        public bool CanSave()
        {
            bool result = !string.IsNullOrWhiteSpace(EditingGame.Name) && 
                         !string.IsNullOrWhiteSpace(EditingGame.Path);
            System.Diagnostics.Debug.WriteLine($"CanSave 评估结果: {result}, Name='{EditingGame.Name}', Path='{EditingGame.Path}'");
            return result;
        }

        #endregion
    }
}