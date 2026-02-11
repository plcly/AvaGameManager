using AvaGameManager.Service.Entities;

namespace AvaGameManager.Service.Services
{
    /// <summary>
    /// 游戏服务接口
    /// </summary>
    public interface IGameService
    {
        /// <summary>
        /// 获取所有游戏
        /// </summary>
        Task<List<GameEntity>> GetAllGamesAsync();

        /// <summary>
        /// 根据ID获取游戏
        /// </summary>
        Task<GameEntity?> GetGameByIdAsync(int id);

        /// <summary>
        /// 添加游戏
        /// </summary>
        Task<int> AddGameAsync(GameEntity game);

        /// <summary>
        /// 更新游戏
        /// </summary>
        Task<bool> UpdateGameAsync(GameEntity game);

        /// <summary>
        /// 删除游戏
        /// </summary>
        Task<bool> DeleteGameAsync(int id);

        /// <summary>
        /// 搜索游戏
        /// </summary>
        Task<List<GameEntity>> SearchGamesAsync(string searchTerm);

        /// <summary>
        /// 初始化默认数据
        /// </summary>
        Task InitializeDefaultDataAsync();

        /// <summary>
        /// 获取数据库路径
        /// </summary>
        string GetDatabasePath();
    }
}