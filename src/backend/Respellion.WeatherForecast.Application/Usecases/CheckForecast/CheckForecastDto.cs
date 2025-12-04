using System.ComponentModel.DataAnnotations;

namespace Respellion.WeatherForecast.Application.Usecases.CheckForecast
{
    public record CheckForecastDto(
        [property: Required] DateOnly Date,
        [property: Required] string Summary,
        [property: Required] TemperatureDto Temperature,
        [property: Required] PrecipationDto Precipation,
        [property: Required] WindDto Wind,
        [property: Required] SunDto Sun
    );

    public record TemperatureDto(
        [property: Required] double Min,
        [property: Required] double Max
    );

    public record PrecipationDto(
        [property: Required] double Probabilty,
        [property: Required] double Amount
    );

    public record WindDto(
        [property: Required] int Beaufort,
        [property: Required] string WindDirection
    );

    public record SunDto(
        [property: Required] double Hours,
        [property: Required] double Uv
    );
}
