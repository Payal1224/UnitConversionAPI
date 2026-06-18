using UnitConversionAPI.Repositories.Interfaces;

namespace UnitConversionAPI.Repositories;

public class ConversionRepository : IConversionRepository
{
    private readonly Dictionary<string, double> _conversionFactors =
        new()
        {
            { "Length_Meter_Feet", 3.28084 },
            { "Length_Feet_Meter", 0.3048 },
            { "Weight_Kg_Pound", 2.20462 },
            { "Weight_Pound_Kg", 0.453592 }
        };

    public double? GetConversionFactor(
        string category,
        string fromUnit,
        string toUnit)
    {
        var key = $"{category}_{fromUnit}_{toUnit}";

        return _conversionFactors.TryGetValue(
            key,
            out var factor)
            ? factor
            : null;
    }
}