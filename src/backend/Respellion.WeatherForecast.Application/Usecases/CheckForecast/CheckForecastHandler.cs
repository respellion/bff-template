using Respellion.WeatherForecast.Domain.Entities;
using Respellion.WeatherForecast.Domain.ValueObjects;

namespace Respellion.WeatherForecast.Application.Usecases.CheckForecast
{
    public class CheckForecastHandler
    {
        public IEnumerable<CheckForecastDto> GetForecasts()
        {
            return Enumerable
                .Range(1, 14)
                .Select(index => new Forecast(
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)), 
                    Temperature.FromFahrenheit(Random.Shared.Next(-20, 100)),
                    Wind.FromKilometersPerHour(Random.Shared.Next(0, 120))))
                .Select(CheckForecastMapper.ToDto);
        }
    }
}
