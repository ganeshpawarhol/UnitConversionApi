namespace UnitConversionApi.Converters;

public class TemperatureConverter : IUnitConverter
{
    private static readonly string[] SupportedUnits =
    {
        "celsius",
        "fahrenheit",
        "kelvin"
    };

    public bool CanConvert(
        string fromUnit,
        string toUnit)
    {
        return SupportedUnits.Contains(
                   fromUnit,
                   StringComparer.OrdinalIgnoreCase)
               &&
               SupportedUnits.Contains(
                   toUnit,
                   StringComparer.OrdinalIgnoreCase);
    }

    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        var celsius = ToCelsius(value, fromUnit);

        return FromCelsius(celsius, toUnit);
    }

    private static double ToCelsius(
        double value,
        string unit)
    {
        return unit.ToLower() switch
        {
            "celsius" => value,
            "fahrenheit" => (value - 32) * 5 / 9,
            "kelvin" => value - 273.15,
            _ => throw new ArgumentException(
                $"Unsupported unit: {unit}")
        };
    }

    private static double FromCelsius(
        double value,
        string unit)
    {
        return unit.ToLower() switch
        {
            "celsius" => value,
            "fahrenheit" => value * 9 / 5 + 32,
            "kelvin" => value + 273.15,
            _ => throw new ArgumentException(
                $"Unsupported unit: {unit}")
        };
    }
}
