using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;

namespace AvaGameManager.Controls
{
    public class GameIconImage : Image
    {
        public static readonly StyledProperty<string> SourcePathProperty =
            AvaloniaProperty.Register<GameIconImage, string>(nameof(SourcePath));

        public string SourcePath
        {
            get => GetValue(SourcePathProperty);
            set => SetValue(SourcePathProperty, value);
        }

        static GameIconImage()
        {
            SourcePathProperty.Changed.AddClassHandler<GameIconImage>((x, e) => x.OnSourcePathChanged(e));
        }

        private async void OnSourcePathChanged(AvaloniaPropertyChangedEventArgs e)
        {
            var newPath = e.NewValue?.ToString();
            
            if (string.IsNullOrEmpty(newPath) || !File.Exists(newPath))
            {
                Source = null;
                return;
            }

            try
            {
                // 在UI线程上异步加载图像
                var bitmap = await Dispatcher.UIThread.InvokeAsync(async () =>
                {
                    // 简单的缓存机制
                    if (File.Exists(newPath))
                    {
                        return new Bitmap(newPath);
                    }
                    return null;
                });

                Source = bitmap;
                System.Diagnostics.Debug.WriteLine($"图像加载成功: {newPath}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"图像加载失败: {ex.Message}");
                Source = null;
            }
        }
    }
}