using Microsoft.Extensions.DependencyInjection;
using Respellion.WeatherForecast.Application.Usecases.CheckForecast;
using Respellion.WeatherForecast.Domain.Extensions;

namespace Respellion.WeatherForecast.Application.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            return services
                .AddTransient<CheckForecastHandler>()
                .AddDomain();
        }
    }
}
