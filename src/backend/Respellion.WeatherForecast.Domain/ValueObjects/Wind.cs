using System.Diagnostics.CodeAnalysis;

namespace Respellion.WeatherForecast.Domain.ValueObjects;

public struct Wind
{
    private Wind(decimal value)
    {
        Value = value;
    }

    private decimal Value { get; }


    public static Wind FromKilometersPerHour(decimal value)
    {
        return new Wind(value);
    }

    public decimal AsKilometersPerHour()
    {
        return Value;
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is Wind temperatureObj)
        {
            return temperatureObj.Value == Value;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}
