using Microsoft.Extensions.DependencyInjection;

namespace Respellion.WeatherForecast.Domain.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IServiceCollection AddDomain(this IServiceCollection services)
        {
            return services;
        }
    }
}
