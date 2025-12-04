using Respellion.Traffic.Domain.Entities;
using Respellion.Traffic.Domain.Repositories;
using System.ComponentModel.DataAnnotations;

namespace Respellion.Traffic.Application.Usecases.Disturbances.Report
{
    public class Handler
    {
        private readonly IRepository<Info> _infoRepository;

        public Handler(IRepository<Info> infoRepository)
        {
            _infoRepository = infoRepository;
        }

        public async Task<Guid> Handle(Dto input)
        {
            var entity = Mapper.ToEntity(input);

            var result = await _infoRepository.InsertOne(entity);

            return result.Id;
        }
    }
}
