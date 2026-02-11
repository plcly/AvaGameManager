using AvaGameManager.Service.Data;
using AvaGameManager.Service.Repositories;
using AvaGameManager.Service.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AvaGameManager.Service.DependencyInjection
{
    /// <summary>
    /// 服务集合扩展类
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 添加游戏管理服务
        /// </summary>
        public static IServiceCollection AddGameServices(this IServiceCollection services)
        {
            services.AddSingleton<DatabaseContext>();
            services.AddScoped<IGameRepository, GameRepository>();
            services.AddScoped<IGameService, GameService>();

            // 初始化数据库
            var serviceProvider = services.BuildServiceProvider();
            var dbContext = serviceProvider.GetRequiredService<DatabaseContext>();
            dbContext.EnsureDatabaseCreated();

            return services;
        }
    }
}