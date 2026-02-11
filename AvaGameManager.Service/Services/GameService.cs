using AvaGameManager.Service.Entities;
using AvaGameManager.Service.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AvaGameManager.Service.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _repository;

        public GameService(IGameRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GameEntity>> GetAllGamesAsync()
        {
            var games = await _repository.GetAllGamesAsync();
            return games.ToList();
        }

        public async Task<GameEntity?> GetGameByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<int> AddGameAsync(GameEntity entity)
        {
            // 验证必需字段
            if (string.IsNullOrWhiteSpace(entity.Name))
                throw new ArgumentException("游戏名称不能为空", nameof(entity.Name));
            
            if (string.IsNullOrWhiteSpace(entity.Path))
                throw new ArgumentException("游戏路径不能为空", nameof(entity.Path));

            return await _repository.AddGameAsync(entity);
        }

        public async Task<bool> UpdateGameAsync(GameEntity entity)
        {
            // 验证必需字段
            if (string.IsNullOrWhiteSpace(entity.Name))
                throw new ArgumentException("游戏名称不能为空", nameof(entity.Name));
            
            if (string.IsNullOrWhiteSpace(entity.Path))
                throw new ArgumentException("游戏路径不能为空", nameof(entity.Path));

            await _repository.UpdateGameAsync(entity);
            return true;
        }

        public async Task<bool> DeleteGameAsync(int id)
        {
            return await _repository.DeleteGameAsync(id);
        }

        public async Task<List<GameEntity>> SearchGamesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                var allGames = await GetAllGamesAsync();
                return allGames;
            }

            var games = await _repository.SearchGamesAsync(searchTerm);
            return games.ToList();
        }

        public async Task InitializeDefaultDataAsync()
        {
            var existingGames = await GetAllGamesAsync();
            if (!existingGames.Any())
            {
                // 添加示例数据
                var sampleGames = new[]
                {
                    new GameEntity
                    {
                        Name = "示例游戏1",
                        Path = @"C:\Games\Sample1\game.exe",
                        IconPath = "",
                        SavePath = @"C:\Users\%USERNAME%\Documents\My Games\Sample1\Saves",
                        BackupPath = @"D:\GameBackups\Sample1",
                        SaveShortcut = "Ctrl+S",
                        LoadShortcut = "Ctrl+L",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new GameEntity
                    {
                        Name = "示例游戏2",
                        Path = @"C:\Games\Sample2\game.exe",
                        IconPath = "",
                        SavePath = @"C:\Users\%USERNAME%\Documents\My Games\Sample2\Saves",
                        BackupPath = @"D:\GameBackups\Sample2",
                        SaveShortcut = "F5",
                        LoadShortcut = "F9",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    }
                };

                foreach (var game in sampleGames)
                {
                    await AddGameAsync(game);
                }
            }
        }

        public string GetDatabasePath()
        {
            return "games.db";
        }
    }
}