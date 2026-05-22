using TemperatureConverter;

namespace TemperatureConverter.UnitTests.XUnit;

public class TemperatureConverterServiceTests
{
    private readonly TemperatureConverterService _service = new();

    [Theory]
    [InlineData(32, 0)]
    [InlineData(212, 100)]
    [InlineData(-40, -40)]
    public void FahrenheitToCelsius_ShouldConvertKnownValues(
        double fahrenheit,
        double expectedCelsius)
    {
        var result = _service.FahrenheitToCelsius(fahrenheit);

        Assert.Equal(expectedCelsius, result, precision: 10);
    }
}
