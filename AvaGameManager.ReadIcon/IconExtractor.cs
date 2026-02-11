using System.Drawing;
using System.IO;

namespace AvaGameManager.ReadIcon
{
    /// <summary>
    /// 图标提取服务实现
    /// </summary>
    public class IconExtractor : IIconExtractor
    {
        private readonly string _iconDirectory;

        public IconExtractor()
        {
            // 创建图标保存目录
            _iconDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Icon");
            if (!Directory.Exists(_iconDirectory))
            {
                Directory.CreateDirectory(_iconDirectory);
            }
        }

        public IconExtractor(string iconDirectory)
        {
            _iconDirectory = iconDirectory;
            if (!Directory.Exists(_iconDirectory))
            {
                Directory.CreateDirectory(_iconDirectory);
            }
        }

        /// <summary>
        /// 从exe文件提取图标并保存
        /// </summary>
        public string? ExtractAndSaveIcon(string exePath, string gameName)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"开始提取图标: exePath={exePath}, gameName={gameName}");
                
                // 验证exe文件是否存在
                if (!File.Exists(exePath))
                {
                    System.Diagnostics.Debug.WriteLine($"EXE文件不存在: {exePath}");
                    return null;
                }

                // 提取图标
                using var icon = Icon.ExtractAssociatedIcon(exePath);
                if (icon == null)
                {
                    System.Diagnostics.Debug.WriteLine("无法提取图标");
                    return null;
                }

                // 生成安全的文件名
                string safeFileName = MakeSafeFileName(gameName);
                string iconFilePath = Path.Combine(_iconDirectory, $"{safeFileName}.png");
                
                System.Diagnostics.Debug.WriteLine($"图标保存路径: {iconFilePath}");

                // 保存图标为PNG格式
                using var bitmap = icon.ToBitmap();
                bitmap.Save(iconFilePath, System.Drawing.Imaging.ImageFormat.Png);
                
                // 确保文件已写入磁盘
                if (File.Exists(iconFilePath))
                {
                    string fullPath = Path.GetFullPath(iconFilePath);
                    System.Diagnostics.Debug.WriteLine($"图标保存成功: {fullPath}");
                    return fullPath; // 返回绝对路径
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("图标文件保存失败");
                    return null;
                }
            }
            catch (Exception ex)
            {
                // 记录错误但不抛出异常
                System.Diagnostics.Debug.WriteLine($"提取图标失败: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"堆栈跟踪: {ex.StackTrace}");
                return null;
            }
        }

        /// <summary>
        /// 将字符串转换为安全的文件名
        /// </summary>
        private string MakeSafeFileName(string fileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var safeName = new string(fileName.Where(c => !invalidChars.Contains(c)).ToArray());
            
            // 如果处理后为空，使用默认名称
            if (string.IsNullOrEmpty(safeName))
            {
                safeName = "game_icon";
            }

            return safeName;
        }
    }
}