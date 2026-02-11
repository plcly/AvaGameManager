using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AvaGameManager.ViewModels;

namespace AvaGameManager.Services
{
    public class HotkeyManager : IDisposable
    {
        #region Windows API Imports
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, HotKeyModifiers fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern IntPtr CreateWindowEx(
            uint dwExStyle,
            IntPtr lpClassName,
            string lpWindowName,
            uint dwStyle,
            int x, int y, int nWidth, int nHeight,
            IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

        [DllImport("user32.dll")]
        private static extern ushort RegisterClassEx(ref WNDCLASSEX lpwcx);

        [DllImport("user32.dll")]
        private static extern IntPtr DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WNDCLASSEX
        {
            public uint cbSize;
            public uint style;
            public WindowProc lpfnWndProc;
            public int cbClsExtra;
            public int cbWndExtra;
            public IntPtr hInstance;
            public IntPtr hIcon;
            public IntPtr hCursor;
            public IntPtr hbrBackground;
            public string lpszMenuName;
            public string lpszClassName;
            public IntPtr hIconSm;
        }

        private delegate IntPtr WindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

        private const uint WM_HOTKEY = 0x0312;
        private const uint WS_OVERLAPPED = 0x00000000;
        private const uint WS_VISIBLE = 0x10000000;
        private const uint CW_USEDEFAULT = 0x80000000;

        [Flags]
        private enum HotKeyModifiers : uint
        {
            MOD_ALT = 0x0001,
            MOD_CONTROL = 0x0002,
            MOD_SHIFT = 0x0004,
            MOD_WIN = 0x0008
        }
        #endregion

        private static WindowProc _wndProcDelegate;
        private static IntPtr _hwnd;
        private static Dictionary<int, Action> _registeredKeys = new();
        private static bool _initialized = false;
        private bool _disposed = false;

        static HotkeyManager()
        {
            CreateMessageWindow();
            // 添加应用程序域卸载事件处理
            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
            AppDomain.CurrentDomain.DomainUnload += OnDomainUnload;
        }

        private static void OnProcessExit(object? sender, EventArgs e)
        {
            Cleanup();
        }

        private static void OnDomainUnload(object? sender, EventArgs e)
        {
            Cleanup();
        }

        private static void Cleanup()
        {
            Debug.WriteLine("正在清理热键管理器...");
            
            // 注销所有热键
            foreach (int id in new List<int>(_registeredKeys.Keys))
            {
                try
                {
                    UnregisterHotKey(_hwnd, id);
                    Debug.WriteLine($"已注销热键 ID: {id}");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"注销热键 {id} 时出错: {ex.Message}");
                }
            }
            
            _registeredKeys.Clear();
            Debug.WriteLine("热键管理器清理完成");
        }

        public void RegisterHotkey(string shortcut, Action action)
        {
            if (string.IsNullOrEmpty(shortcut) || action == null)
                return;

            try
            {
                var (modifiers, vk) = ParseShortcut(shortcut);
                if (vk != 0)
                {
                    int id = (int)vk + ((int)modifiers * 0x10000);
                    
                    if (_registeredKeys.ContainsKey(id))
                    {
                        Debug.WriteLine($"热键已存在: {shortcut}");
                        return;
                    }

                    if (!RegisterHotKey(_hwnd, id, modifiers, vk))
                    {
                        throw new Win32Exception();
                    }

                    _registeredKeys.Add(id, action);
                    Debug.WriteLine($"已注册热键: {shortcut} (ID: {id})");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"注册热键失败 {shortcut}: {ex.Message}");
            }
        }

        public void UnregisterHotkey(string shortcut)
        {
            try
            {
                var (modifiers, vk) = ParseShortcut(shortcut);
                if (vk != 0)
                {
                    int id = (int)vk + ((int)modifiers * 0x10000);
                    
                    if (_registeredKeys.ContainsKey(id))
                    {
                        UnregisterHotKey(_hwnd, id);
                        _registeredKeys.Remove(id);
                        Debug.WriteLine($"已注销热键: {shortcut}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"注销热键失败 {shortcut}: {ex.Message}");
            }
        }

        private static void CreateMessageWindow()
        {
            if (_initialized)
                return;

            try
            {
                // 确保委托不会被垃圾回收
                _wndProcDelegate = new WindowProc(WndProc);

                var wndClassEx = new WNDCLASSEX
                {
                    cbSize = (uint)Marshal.SizeOf<WNDCLASSEX>(),
                    lpfnWndProc = _wndProcDelegate,
                    hInstance = GetModuleHandle(null),
                    lpszClassName = "AvaGameManagerHotkeyWindow" + Guid.NewGuid()
                };

                ushort atom = RegisterClassEx(ref wndClassEx);
                if (atom == 0)
                    throw new Win32Exception();

                _hwnd = CreateWindowEx(0, (IntPtr)atom, null, WS_OVERLAPPED,
                    0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                
                if (_hwnd == IntPtr.Zero)
                    throw new Win32Exception();

                _initialized = true;
                Debug.WriteLine("热键消息窗口创建成功");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"创建热键消息窗口失败: {ex.Message}");
                throw;
            }
        }

        private static IntPtr WndProc(IntPtr hwnd, uint uMsg, IntPtr wParam, IntPtr lParam)
        {
            if (uMsg == WM_HOTKEY && _registeredKeys.TryGetValue((int)wParam, out var action))
            {
                Debug.WriteLine($"热键被触发: ID={(int)wParam}");
                action();
            }

            return DefWindowProc(hwnd, uMsg, wParam, lParam);
        }

        private (HotKeyModifiers modifiers, uint vk) ParseShortcut(string shortcut)
        {
            if (string.IsNullOrEmpty(shortcut))
                return (0, 0);

            try
            {
                var parts = shortcut.Split('+');
                HotKeyModifiers modifiers = 0;
                uint vk = 0;

                foreach (var part in parts)
                {
                    var trimmedPart = part.Trim().ToUpper();
                    
                    // 解析修饰键
                    switch (trimmedPart)
                    {
                        case "CTRL":
                        case "CONTROL":
                            modifiers |= HotKeyModifiers.MOD_CONTROL;
                            break;
                        case "ALT":
                            modifiers |= HotKeyModifiers.MOD_ALT;
                            break;
                        case "SHIFT":
                            modifiers |= HotKeyModifiers.MOD_SHIFT;
                            break;
                        case "WIN":
                        case "WINDOWS":
                            modifiers |= HotKeyModifiers.MOD_WIN;
                            break;
                        default:
                            // 解析普通键
                            vk = ParseVirtualKey(trimmedPart);
                            break;
                    }
                }

                return (modifiers, vk);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"解析热键失败 {shortcut}: {ex.Message}");
                return (0, 0);
            }
        }

        private uint ParseVirtualKey(string keyStr)
        {
            // 处理字母键
            if (keyStr.Length == 1 && char.IsLetter(keyStr[0]))
            {
                return (uint)char.ToUpper(keyStr[0]);
            }
            
            // 处理数字键
            if (keyStr.Length == 1 && char.IsDigit(keyStr[0]))
            {
                return (uint)char.ToUpper(keyStr[0]);
            }
            
            // 处理功能键
            if (keyStr.StartsWith("F") && keyStr.Length > 1)
            {
                if (int.TryParse(keyStr.Substring(1), out int fnNumber) && 
                    fnNumber >= 1 && fnNumber <= 12)
                {
                    return 0x70 + (uint)(fnNumber - 1); // VK_F1 = 0x70
                }
            }
            
            // 处理特殊键
            return keyStr switch
            {
                "ENTER" => 0x0D,      // VK_RETURN
                "ESC" or "ESCAPE" => 0x1B,  // VK_ESCAPE
                "SPACE" => 0x20,      // VK_SPACE
                "TAB" => 0x09,        // VK_TAB
                "BACKSPACE" => 0x08,  // VK_BACK
                "DELETE" => 0x2E,     // VK_DELETE
                "INSERT" => 0x2D,     // VK_INSERT
                "HOME" => 0x24,       // VK_HOME
                "END" => 0x23,        // VK_END
                "PAGEUP" => 0x21,     // VK_PRIOR
                "PAGEDOWN" => 0x22,   // VK_NEXT
                "UP" => 0x26,         // VK_UP
                "DOWN" => 0x28,       // VK_DOWN
                "LEFT" => 0x25,       // VK_LEFT
                "RIGHT" => 0x27,      // VK_RIGHT
                _ => 0
            };
        }

        public static async Task SaveGameFiles(string savePath, string backupPath)
        {
            if (string.IsNullOrEmpty(savePath) || string.IsNullOrEmpty(backupPath))
                return;

            try
            {
                if (!Directory.Exists(savePath))
                {
                    Debug.WriteLine($"存档路径不存在: {savePath}");
                    return;
                }

                // 创建备份文件夹名称：yyyyMMddHHmmss
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HH_mm_ss");
                string backupFolder = Path.Combine(backupPath, timestamp);
                
                Directory.CreateDirectory(backupFolder);

                // 复制所有文件
                CopyDirectory(savePath, backupFolder);

                Debug.WriteLine($"游戏存档已保存到: {backupFolder}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"保存游戏存档失败: {ex.Message}");
            }
        }

        public static async Task LoadGameFiles(string savePath, string backupPath)
        {
            if (string.IsNullOrEmpty(savePath) || string.IsNullOrEmpty(backupPath))
                return;

            try
            {
                if (!Directory.Exists(backupPath))
                {
                    Debug.WriteLine($"备份路径不存在: {backupPath}");
                    return;
                }

                // 获取最新的备份文件夹
                var backupFolders = Directory.GetDirectories(backupPath);
                if (backupFolders.Length == 0)
                {
                    Debug.WriteLine("没有找到备份文件夹");
                    return;
                }

                string latestBackup = GetLatestDirectory(backupFolders);
                
                if (!Directory.Exists(latestBackup))
                {
                    Debug.WriteLine($"最新备份文件夹不存在: {latestBackup}");
                    return;
                }

                // 清空当前存档目录
                if (Directory.Exists(savePath))
                {
                    Directory.Delete(savePath, true);
                }
                
                Directory.CreateDirectory(savePath);

                // 复制最新备份的内容
                CopyDirectory(latestBackup, savePath);

                Debug.WriteLine($"游戏存档已从 {latestBackup} 恢复");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"恢复游戏存档失败: {ex.Message}");
            }
        }

        private static string GetLatestDirectory(string[] directories)
        {
            DateTime latestTime = DateTime.MinValue;
            string latestDir = string.Empty;

            foreach (string dir in directories)
            {
                DirectoryInfo dirInfo = new DirectoryInfo(dir);
                if (dirInfo.LastWriteTime > latestTime)
                {
                    latestTime = dirInfo.LastWriteTime;
                    latestDir = dir;
                }
            }

            return latestDir;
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

        public void Dispose()
        {
            if (!_disposed)
            {
                Debug.WriteLine("正在释放热键管理器实例...");
                
                // 注销所有热键
                foreach (int id in new List<int>(_registeredKeys.Keys))
                {
                    try
                    {
                        UnregisterHotKey(_hwnd, id);
                        Debug.WriteLine($"已注销热键 ID: {id}");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"注销热键 {id} 时出错: {ex.Message}");
                    }
                }
                
                _registeredKeys.Clear();
                _disposed = true;
                Debug.WriteLine("热键管理器实例释放完成");
            }
        }
    }
}