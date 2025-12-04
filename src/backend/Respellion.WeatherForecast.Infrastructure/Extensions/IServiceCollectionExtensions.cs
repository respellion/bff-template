using Microsoft.Extensions.DependencyInjection;

namespace Respellion.WeatherForecast.Infrastructure.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            return services;
        }
    }
}
