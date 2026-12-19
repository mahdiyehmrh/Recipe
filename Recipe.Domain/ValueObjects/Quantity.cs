namespace Domain.ValueObjects;

public sealed class Quantity
{
    public decimal Value { get; }

    private Quantity(decimal value)
    {
        Value = value;
    }

    public static Quantity Create(decimal value)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be greater than zero.");

        return new Quantity(value);
    }

}