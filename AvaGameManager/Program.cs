using System;
using Avalonia;
using AvaGameManager.Service.DependencyInjection;
using AvaGameManager.ReadIcon.DependencyInjection;
using AvaGameManager.Service.Services;
using AvaGameManager.ReadIcon;
using AvaGameManager.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace AvaGameManager
{
    internal sealed class Program
    {
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args) => BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
        {
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddGameServices();
            serviceCollection.AddIconExtractor();
            
            var serviceProvider = serviceCollection.BuildServiceProvider();

            // 手动创建ViewModel并注入服务依赖
            var gameService = serviceProvider.GetRequiredService<IGameService>();
            var iconExtractor = serviceProvider.GetRequiredService<IIconExtractor>();
            var mainWindowViewModel = new MainWindowViewModel(gameService, iconExtractor);

            return AppBuilder.Configure(() => new App(serviceProvider, mainWindowViewModel))
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace();
        }
    }
}