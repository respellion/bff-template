using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Respellion.Traffic.Application.Usecases.Disturbances.Report
{
    public record Dto(
        [Required] string RoadName,
        [Required] string Direction,
        [Required] string Condition,
        [Required] int AverageSpeed,        // in km/h
        [Required] int DelayInMinutes,
        [Required] double DistanceAffected, // in kilometers
        [Required] string Location,         // Nearby city
        [Required] DateTime LastUpdated,
        [Required] bool IsIncident
    );
}
