using Microsoft.AspNetCore.Mvc;
using Recipe.Api.Dtos;
using Recipe.Api.Services;

namespace Recipe.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RecipesController(RecipeService recipeService) : ControllerBase
{
    private readonly RecipeService _recipeService = recipeService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RecipeResponseDto>>> GetAllRecipes()
    {
        var result = await _recipeService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IEnumerable<RecipeResponseDto>>> GetRecipeDetails(string id)
    {
        if (!Guid.TryParse(id, out Guid guid))
        {
            return BadRequest();
        }
        var result = await _recipeService.GetByIdAsync(guid);

        return Ok(result);
    }

    [HttpGet("prompt/{prompt}")]
    public async Task<ActionResult<RecipeResponseDto>> PromptRecipe(string prompt)
    {
        var result = await _recipeService.GenerateRecipeAsync(prompt);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<RecipeResponseDto>> AddRecipe(RecipeRequestDto request)
    {
        var result = await _recipeService.AddRecipeAsync(request);

        return CreatedAtAction(
            nameof(GetRecipeDetails),
            new { id = result.Id },
            result);
    }

    [HttpPut]
    public async Task<ActionResult> RefreshRecipe(RefreshPrompt request)
    {
        await _recipeService.RefreshRecipeAsync(request);
        return NoContent();
    }
}