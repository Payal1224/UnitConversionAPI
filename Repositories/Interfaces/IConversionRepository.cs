namespace UnitConversionAPI.Repositories.Interfaces;

public interface IConversionRepository
{
    double? GetConversionFactor(
        string category,
        string fromUnit,
        string toUnit);
}