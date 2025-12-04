using Respellion.WeatherForecast.Domain.ValueObjects;

namespace Respellion.WeatherForecast.Domain.Entities;

public class Forecast
{
    public Forecast(DateOnly date, Temperature temperature, Wind wind)
    {
        Temperature = temperature;
        Wind = wind;
        Date = date;
    }

    public DateOnly Date { get; }

    public Temperature Temperature { get; }

    public Wind Wind { get; } 
}
