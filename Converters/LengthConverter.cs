
namespace UnitConversionApi.Converters;
public class LengthConverter : IUnitConverter
{
    private readonly Dictionary<string,double> _units = new(StringComparer.OrdinalIgnoreCase)
    {
        { "meter", 1 },
        {"kilometer", 1000 },
        {"centimeter", 0.01 },
        {"millimeter", 0.001 },
        {"foot", 0.3048 },
        {"inch", 0.0254 },
        {"yard", 0.9144 },
        {"mile", 1609.344 }
    };
    public bool CanConvert(string fromUnit,string toUnit)
    {
        return _units.ContainsKey(fromUnit)
            && _units.ContainsKey(toUnit);
    }
    public double Convert(double value,string fromUnit,string toUnit)
    {
        var fromFactor = _units[fromUnit];
        var toFactor = _units[toUnit];
        return value * fromFactor / toFactor;
    }
}
