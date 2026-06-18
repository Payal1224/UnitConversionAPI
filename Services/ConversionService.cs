using UnitConversionAPI.Repositories.Interfaces;
using UnitConversionAPI.Services.Interfaces;

namespace UnitConversionAPI.Services;

public class ConversionService : IConversionService
{
    private readonly IConversionRepository _repository;

    public ConversionService(
        IConversionRepository repository)
    {
        _repository = repository;
    }

    public double Convert(
        string category,
        string fromUnit,
        string toUnit,
        double value)
    {
        if (category.Equals(
            "Temperature",
            StringComparison.OrdinalIgnoreCase))
        {
            return ConvertTemperature(
                fromUnit,
                toUnit,
                value);
        }

        var factor =
            _repository.GetConversionFactor(
                category,
                fromUnit,
                toUnit);

        if (factor == null)
            throw new Exception(
                "Conversion not supported.");

        return value * factor.Value;
    }

    private double ConvertTemperature(
        string from,
        string to,
        double value)
    {
        if (from.Equals(
            "Celsius",
            StringComparison.OrdinalIgnoreCase)
            &&
            to.Equals(
            "Fahrenheit",
            StringComparison.OrdinalIgnoreCase))
        {
            return (value * 9 / 5) + 32;
        }

        if (from.Equals(
            "Fahrenheit",
            StringComparison.OrdinalIgnoreCase)
            &&
            to.Equals(
            "Celsius",
            StringComparison.OrdinalIgnoreCase))
        {
            return (value - 32) * 5 / 9;
        }

        throw new Exception(
            "Temperature conversion not supported.");
    }
}