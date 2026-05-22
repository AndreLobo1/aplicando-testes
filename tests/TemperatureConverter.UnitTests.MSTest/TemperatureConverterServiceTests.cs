using Microsoft.VisualStudio.TestTools.UnitTesting;
using TemperatureConverter;

namespace TemperatureConverter.UnitTests.MSTest;

[TestClass]
public class TemperatureConverterServiceTests
{
    private readonly TemperatureConverterService _service = new();

    [DataTestMethod]
    [DataRow(32, 0)]
    [DataRow(212, 100)]
    [DataRow(-40, -40)]
    public void FahrenheitToCelsius_ShouldConvertKnownValues(
        double fahrenheit,
        double expectedCelsius)
    {
        var result = _service.FahrenheitToCelsius(fahrenheit);

        Assert.AreEqual(expectedCelsius, result, 0.0000000001);
    }
}
