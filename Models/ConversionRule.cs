namespace UnitConversionAPI.Models;

public class ConversionRule
{
    public string Category { get; set; } = string.Empty;

    public string FromUnit { get; set; } = string.Empty;

    public string ToUnit { get; set; } = string.Empty;

    public double Factor { get; set; }
}