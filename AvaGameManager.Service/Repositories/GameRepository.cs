using AvaGameManager.Service.Data;
using AvaGameManager.Service.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AvaGameManager.Service.Repositories
{
    /// <summary>
    /// 游戏仓储实现
    /// </summary>
    public class GameRepository : IGameRepository
    {
        private readonly DatabaseContext _context;

        public GameRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<List<GameEntity>> GetAllAsync()
        {
            return await _context.Games.ToListAsync();
        }

        public async Task<GameEntity?> GetByIdAsync(int id)
        {
            return await _context.Games.FindAsync(id);
        }

        public async Task<int> AddAsync(GameEntity game)
        {
            // 确保新属性有默认值
            game.SavePath = game.SavePath ?? "";
            game.BackupPath = game.BackupPath ?? "";
            game.CreatedAt = System.DateTime.Now;
            game.UpdatedAt = System.DateTime.Now;
            
            _context.Games.Add(game);
            await _context.SaveChangesAsync();
            return game.Id;
        }

        public async Task<bool> UpdateAsync(GameEntity game)
        {
            // 确保新属性不为null
            game.SavePath = game.SavePath ?? "";
            game.BackupPath = game.BackupPath ?? "";
            game.UpdatedAt = System.DateTime.Now;
            
            _context.Games.Update(game);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game != null)
            {
                _context.Games.Remove(game);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<GameEntity>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.Games
                .Where(g => g.Name.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task InitializeDefaultDataAsync()
        {
            // 这个方法可以在Service层实现
            await Task.CompletedTask;
        }

        // 实现接口要求的方法
        public async Task<IEnumerable<GameEntity>> GetAllGamesAsync()
        {
            var games = await GetAllAsync();
            return games;
        }

        public async Task<int> AddGameAsync(GameEntity entity)
        {
            return await AddAsync(entity);
        }

        public async Task UpdateGameAsync(GameEntity entity)
        {
            await UpdateAsync(entity);
        }

        public async Task<bool> DeleteGameAsync(int id)
        {
            return await DeleteAsync(id);
        }

        public async Task<IEnumerable<GameEntity>> SearchGamesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllGamesAsync();

            var games = await SearchAsync(searchTerm);
            return games;
        }
    }
}