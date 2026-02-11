using System;
using System.Linq;
using AvaGameManager.ViewModels;
using AvaGameManager.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;

namespace AvaGameManager
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly MainWindowViewModel _mainWindowViewModel;

        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        public App(IServiceProvider serviceProvider, MainWindowViewModel mainWindowViewModel)
        {
            _serviceProvider = serviceProvider;
            _mainWindowViewModel = mainWindowViewModel;
            ServiceProvider = serviceProvider;
        }

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
                // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
                DisableAvaloniaDataAnnotationValidation();
                
                desktop.MainWindow = new MainWindow
                {
                    DataContext = _mainWindowViewModel,
                };

                // 添加应用程序退出事件处理
                desktop.ShutdownRequested += OnShutdownRequested;
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void OnShutdownRequested(object? sender, ShutdownRequestedEventArgs e)
        {
            // 应用程序即将关闭时，确保热键管理器正确清理
            // 由于HotkeyManager是静态的，这里不需要特别处理
            // 但我们可以添加日志记录
            System.Diagnostics.Debug.WriteLine("应用程序正在关闭，热键管理器将自动清理");
        }

        private void DisableAvaloniaDataAnnotationValidation()
        {
            // Get an array of plugins to remove
            var dataValidationPluginsToRemove =
                BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

            // remove each entry found
            foreach (var plugin in dataValidationPluginsToRemove)
            {
                BindingPlugins.DataValidators.Remove(plugin);
            }
        }
    }
}