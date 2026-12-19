using Domain.Commons;

namespace Domain.ValueObjects;

public sealed class MeasurementUnit
{
    public MeasurementUnits Value { get; }

    private MeasurementUnit(MeasurementUnits value)
    {
        Value = value;
    }

    public static MeasurementUnit Create(MeasurementUnits value)
    {
        if (!Enum.IsDefined(typeof(MeasurementUnits), value))
            throw new ArgumentOutOfRangeException(nameof(value), "Invalid measurement unit.");

        return new MeasurementUnit(value);
    }
}