namespace TemperatureConverter;

public class TemperatureConverterService
{
    public double FahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) / 1.8;
    }
}
