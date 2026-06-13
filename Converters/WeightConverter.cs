
namespace UnitConversionApi.Converters;
public class WeightConverter : IUnitConverter
{
    private readonly Dictionary<string, double> _units = new(StringComparer.OrdinalIgnoreCase)
    {
        {"kilometer", 1 },
        {"gram", 0.001 },
        {"milligram", 0.000001 },
        {"pound", 0.45359237 },
        {"ounce", 0.028349523125 }
    };
    public bool CanConvert(string fromUnit, string toUnit)
    {
        return _units.ContainsKey(fromUnit)
            && _units.ContainsKey(toUnit);
    }
    public double Convert(double value, string fromUnit, string toUnit)
    {
        var fromFactor = _units[fromUnit];
        var toFactor = _units[toUnit];

        return value * fromFactor / toFactor;
    }
}
