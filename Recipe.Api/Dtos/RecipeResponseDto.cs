using Recipe.Api.Dtos;
using Recipe.Api.Models;

namespace Recipe.Api;

public record class RecipeResponseDto
(
    Guid Id,
    string Name,
    string Category,
    List<StepDto> Steps
)
{
    public static RecipeResponseDto MapToDto(AiRecipe recipe)
    {
        var steps = recipe.Steps.Select(s => new StepDto
        (
            s.StepDir,
            s.Ingredients.Select(i => new IngredientDto(i.Name, i.Measurement)).ToList()
        )).ToList();

        return new RecipeResponseDto(recipe.Id, recipe.Name, recipe.Category, steps);
    }
}