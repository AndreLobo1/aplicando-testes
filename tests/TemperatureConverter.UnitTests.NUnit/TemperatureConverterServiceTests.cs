using TemperatureConverter;

namespace TemperatureConverter.UnitTests.NUnit;

public class TemperatureConverterServiceTests
{
    private TemperatureConverterService _service = null!;

    [SetUp]
    public void Setup()
    {
        _service = new TemperatureConverterService();
    }

    [TestCase(32, 0)]
    [TestCase(212, 100)]
    [TestCase(-40, -40)]
    public void FahrenheitToCelsius_ShouldConvertKnownValues(
        double fahrenheit,
        double expectedCelsius)
    {
        var result = _service.FahrenheitToCelsius(fahrenheit);

        Assert.That(result, Is.EqualTo(expectedCelsius).Within(0.0000000001));
    }
}
