using Respellion.WeatherForecast.Domain.Entities;

namespace Respellion.WeatherForecast.Application.Usecases.CheckForecast
{
    internal static class CheckForecastMapper
    {
        public static CheckForecastDto ToDto(Forecast entity)
        {
            return new CheckForecastDto
            (
                Date: entity.Date,
                Summary: "TODO",
                Temperature: new TemperatureDto(Min: entity.Temperature.AsCelcius(), Max: entity.Temperature.AsCelcius()),
                Precipation: new PrecipationDto(Probabilty: 0, Amount: 0),
                Wind: new WindDto((int)entity.Wind.AsKilometersPerHour(), "N"),
                Sun: new SunDto(0, 0)
            );
        }
    }
}
