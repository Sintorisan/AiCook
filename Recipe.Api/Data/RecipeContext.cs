using Microsoft.EntityFrameworkCore;
using Recipe.Api.Models;

namespace Recipe.Api.Data;

public class RecipeContext : DbContext
{
    public RecipeContext(DbContextOptions<RecipeContext> opt) : base(opt) { }

    public DbSet<AiRecipe> Recipes { get; set; }
    public DbSet<Step> Steps { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
}
