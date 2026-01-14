
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recipe.Api.Data;
using Recipe.Api.Dtos;
using Recipe.Api.Models;

namespace Recipe.Api.Services;

public class RecipeService
{
    private readonly RecipeContext _context;
    private readonly AiService _aiService;

    public RecipeService(RecipeContext context, AiService aiService)
    {
        _context = context;
        _aiService = aiService;
    }


    public async Task<RecipeResponseDto> AddRecipeAsync(RecipeRequestDto request)
    {
        var recipe = new AiRecipe
        {
            Name = request.Name,
            Category = request.Category,
            Steps = request.Steps.Select(s => new Step
            {
                StepDir = s.StepDir,
                Ingredients = s.Ingredients.Select(i => new Ingredient
                {
                    Name = i.Name,
                    Measurement = i.Measurement
                }).ToList()
            }).ToList()
        };

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        return RecipeResponseDto.MapToDto(recipe);
    }

    public async Task<IEnumerable<RecipeResponseDto>> GetAllAsync()
    {
        var response = _context.Recipes
            .Include(r => r.Steps)
            .ThenInclude(s => s.Ingredients);

        return await response.Select(r => RecipeResponseDto.MapToDto(r)).ToListAsync();
    }

    public async Task<RecipeResponseDto?> GetByIdAsync(Guid id)
    {
        var response = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
        if (response is null)
        {
            return null;
        }

        return RecipeResponseDto.MapToDto(response);
    }

    public async Task RefreshRecipeAsync(RefreshPrompt request)
    {
        throw new NotImplementedException();
    }

    public async Task<RecipeResponseDto> GenerateRecipeAsync(string request)
    {
        var aiResponse = await _aiService.GenerateRecipe(request);

        return RecipeResponseDto.MapToDto(aiResponse);
    }
}
