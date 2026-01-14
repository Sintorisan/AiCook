namespace Recipe.Api.Models;

public class AiRecipe
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<Step> Steps { get; set; } = new();
}

public class Step
{
    public Guid Id { get; set; }
    public string StepDir { get; set; } = string.Empty;
    public List<Ingredient> Ingredients { get; set; } = new();
}

public class Ingredient
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Measurement { get; set; } = string.Empty;
}