namespace AvaGameManager.ReadIcon
{
    /// <summary>
    /// 图标提取服务接口
    /// </summary>
    public interface IIconExtractor
    {
        /// <summary>
        /// 从exe文件提取图标并保存
        /// </summary>
        /// <param name="exePath">exe文件路径</param>
        /// <param name="gameName">游戏名称（用于生成文件名）</param>
        /// <returns>保存的图标文件路径，如果失败则返回null</returns>
        string? ExtractAndSaveIcon(string exePath, string gameName);
    }
}