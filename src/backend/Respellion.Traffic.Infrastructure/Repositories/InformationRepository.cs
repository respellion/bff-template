using Respellion.Traffic.Domain.Repositories;
using Respellion.Traffic.Infrastructure.Mappers;
using InfoEntity = Respellion.Traffic.Domain.Entities.Info;
using InfoModel = Respellion.Traffic.Infrastructure.Models.Info;

namespace Respellion.Traffic.Infrastructure.Repositories
{
    public class InformationRepository : IRepository<InfoEntity>
    {

        public async IAsyncEnumerable<InfoEntity> FindAll()
        {
            yield return null;
        }

        public async Task<InfoEntity> InsertOne(InfoEntity entity)
        {
            return null;
        }
    }
}
