using Recipe.Api.Models;

namespace Recipe.Api.Dtos;

public record RecipeRequestDto
(
    string Name,
    string Category,
    List<StepDto> Steps
);

public record StepDto
(
    string StepDir,
    List<IngredientDto> Ingredients
);

public record IngredientDto(
    string Name,
    string Measurement
);

public record PromptRequestDto
(
    string Prompt
);

public record RefreshPrompt(
    string Prompt,
    RecipeRequestDto Recipe
);