using Microsoft.Extensions.DependencyInjection;
using ReportDisturbanceHandler = Respellion.Traffic.Application.Usecases.Disturbances.Report.Handler;

namespace Respellion.Traffic.Application.Extensions
{
    public static class Extensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            return services.AddScoped<ReportDisturbanceHandler>();
        }
    }
}
