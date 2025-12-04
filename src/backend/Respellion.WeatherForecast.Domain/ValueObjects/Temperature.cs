using System.Diagnostics.CodeAnalysis;

namespace Respellion.WeatherForecast.Domain.ValueObjects;

public struct Temperature
{
    private Temperature(int value)
    {
        Value = value;
    }

    private int Value { get; }

    public static Temperature FromCelsius(int value)
    {
        return new Temperature(value);
    }

    public static Temperature FromFahrenheit(int value)
    {
        return new Temperature((value - 32) * 5 / 9);
    }

    public int AsCelcius()
    {
        return Value;
    }

    public int AsFahrenheit()
    {
        return (Value * 9 / 5) + 32;
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is Temperature temperatureObj)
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
