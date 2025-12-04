using Azure.Identity;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Respellion.Traffic.Domain.Entities;
using Respellion.Traffic.Domain.Repositories;
using Respellion.Traffic.Infrastructure.Repositories;

namespace Respellion.Traffic.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        return services.AddScoped<IRepository<Info>, InformationRepository>();
    }
}
