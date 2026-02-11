namespace AvaGameManager.Service.Entities
{
    /// <summary>
    /// 游戏实体类，用于数据库存储
    /// </summary>
    public class GameEntity
    {
        /// <summary>
        /// 游戏ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 游戏路径
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 图标路径
        /// </summary>
        public string IconPath { get; set; } = string.Empty;

        /// <summary>
        /// 存档路径
        /// </summary>
        public string SavePath { get; set; } = string.Empty;

        /// <summary>
        /// 备份路径
        /// </summary>
        public string BackupPath { get; set; } = string.Empty;

        /// <summary>
        /// 保存快捷键
        /// </summary>
        public string SaveShortcut { get; set; } = string.Empty;

        /// <summary>
        /// 读取快捷键
        /// </summary>
        public string LoadShortcut { get; set; } = string.Empty;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}