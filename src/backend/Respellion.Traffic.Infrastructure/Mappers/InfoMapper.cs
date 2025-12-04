using InfoEntity = Respellion.Traffic.Domain.Entities.Info;
using InfoModel = Respellion.Traffic.Infrastructure.Models.Info;

namespace Respellion.Traffic.Infrastructure.Mappers
{
    internal static class InfoMapper
    {
        public static InfoModel ToModel(InfoEntity input)
        {
            return new InfoModel
            {
                Id = input.Id,
                RoadName = input.RoadName,
                Direction = input.Direction,
                Condition = input.Condition,
                AverageSpeed = input.AverageSpeed,
                DelayInMinutes = input.DelayInMinutes,
                DistanceAffected = input.DistanceAffected,
                Location = input.Location,
                LastUpdated = input.LastUpdated,
                IsIncident = input.IsIncident
            };
        }

        public static InfoEntity ToEntity(InfoModel input)
        {
            return new InfoEntity
            {
                Id = input.Id,
                RoadName = input.RoadName,
                Direction = input.Direction,
                Condition = input.Condition,
                AverageSpeed = input.AverageSpeed,
                DelayInMinutes = input.DelayInMinutes,
                DistanceAffected = input.DistanceAffected,
                Location = input.Location,
                LastUpdated = input.LastUpdated,
                IsIncident = input.IsIncident
            };
        }
    }
}
