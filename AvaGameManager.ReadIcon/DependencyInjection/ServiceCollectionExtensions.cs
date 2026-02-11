using Microsoft.Extensions.DependencyInjection;

namespace AvaGameManager.ReadIcon.DependencyInjection
{
    /// <summary>
    /// 服务集合扩展类
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 添加图标提取服务
        /// </summary>
        public static IServiceCollection AddIconExtractor(this IServiceCollection services)
        {
            services.AddScoped<IIconExtractor, IconExtractor>();
            return services;
        }
    }
}