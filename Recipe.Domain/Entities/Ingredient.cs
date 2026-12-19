using Domain.ValueObjects;

namespace Domain.Entities;

public sealed class Ingredient
{
    public Guid Id { get; }

    public string Name { get; }

    public Quantity Quantity { get; }

    public MeasurementUnit MeasurementUnit { get; }

    internal Ingredient(string name, Quantity quantity, MeasurementUnit measurementUnit)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ingredient name is required.", nameof(name));

        ArgumentNullException.ThrowIfNull(quantity);
        ArgumentNullException.ThrowIfNull(measurementUnit);

        Id = Guid.NewGuid();
        Name = name.Trim();
        Quantity = quantity;
        MeasurementUnit = measurementUnit;
    }
}