using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("Ingredients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Name)
            .UseCollation("NOCASE");

        builder.Property(x => x.Quantity)
            .HasConversion(
                quantity => quantity.Value,
                value => Domain.ValueObjects.Quantity.Create(value))
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.MeasurementUnit)
            .HasConversion(
                unit => unit.Value,
                value => Domain.ValueObjects.MeasurementUnit.Create(value))
            .IsRequired();

        builder.HasIndex("RecipeId", nameof(Ingredient.Name))
            .IsUnique();
    }
}