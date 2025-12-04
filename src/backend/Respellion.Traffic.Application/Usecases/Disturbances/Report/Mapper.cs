using Respellion.Traffic.Domain.Entities;

namespace Respellion.Traffic.Application.Usecases.Disturbances.Report
{
    internal static class Mapper
    {
        /// <summary>
        /// Maps from the original class to the record (without Id)
        /// </summary>
        public static Dto ToDto(Info original)
        {
            return new Dto(
                RoadName: original.RoadName,
                Direction: original.Direction,
                Condition: original.Condition,
                AverageSpeed: original.AverageSpeed,
                DelayInMinutes: original.DelayInMinutes,
                DistanceAffected: original.DistanceAffected,
                Location: original.Location,
                LastUpdated: original.LastUpdated,
                IsIncident: original.IsIncident
            );
        }

        /// <summary>
        /// Maps from the record back to the original class (with generated Id)
        /// </summary>
        public static Info ToEntity(Dto record)
        {
            return new Info
            {
                Id = Guid.NewGuid(),
                RoadName = record.RoadName,
                Direction = record.Direction,
                Condition = record.Condition,
                AverageSpeed = record.AverageSpeed,
                DelayInMinutes = record.DelayInMinutes,
                DistanceAffected = record.DistanceAffected,
                Location = record.Location,
                LastUpdated = record.LastUpdated,
                IsIncident = record.IsIncident
            };
        }
    }
}
