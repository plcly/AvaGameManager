using AvaGameManager.Service.Entities;

namespace AvaGameManager.Service.Repositories
{
    /// <summary>
    /// 游戏仓储接口
    /// </summary>
    public interface IGameRepository
    {
        /// <summary>
        /// 获取所有游戏
        /// </summary>
        Task<List<GameEntity>> GetAllAsync();

        /// <summary>
        /// 根据ID获取游戏
        /// </summary>
        Task<GameEntity?> GetByIdAsync(int id);

        /// <summary>
        /// 添加游戏
        /// </summary>
        Task<int> AddAsync(GameEntity game);

        /// <summary>
        /// 更新游戏
        /// </summary>
        Task<bool> UpdateAsync(GameEntity game);

        /// <summary>
        /// 删除游戏
        /// </summary>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// 搜索游戏
        /// </summary>
        Task<List<GameEntity>> SearchAsync(string searchTerm);

        /// <summary>
        /// 初始化默认数据
        /// </summary>
        Task InitializeDefaultDataAsync();

        // 新增的方法
        Task<IEnumerable<GameEntity>> GetAllGamesAsync();
        Task<int> AddGameAsync(GameEntity entity);
        Task UpdateGameAsync(GameEntity entity);
        Task<bool> DeleteGameAsync(int id);
        Task<IEnumerable<GameEntity>> SearchGamesAsync(string searchTerm);
    }
}