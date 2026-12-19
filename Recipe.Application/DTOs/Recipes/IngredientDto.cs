using System.ComponentModel.DataAnnotations;
using Domain.Commons;

namespace Recipe.Application.DTOs.Recipes;

public sealed class IngredientDto
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Ingredient name is required.")]
    [MaxLength(150, ErrorMessage = "Ingredient name cannot exceed 150 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Quantity must be greater than zero.")]
    public decimal Quantity { get; set; }

    [Required(ErrorMessage = "Measurement unit is required.")]
    [EnumDataType(typeof(MeasurementUnits), ErrorMessage = "Invalid measurement unit.")]
    public MeasurementUnits MeasurementUnit { get; set; }
}