export interface Ingredient {
    name: string;
    measurement: string;
}

export interface Step {
    stepDir: string;
    ingredients: Ingredient[];
}

export interface RecipeResponseDto {
    id: string;
    name: string;
    category: string;
    steps: Step[];
}

export interface RecipeRequestDto {
    name: string;
    category: string;
    steps: Step[];
}

const BASE_URL = "http://localhost:5270/api/recipes";

export async function promptRecipe(prompt: string): Promise<RecipeResponseDto> {
    const res = await fetch(`${BASE_URL}/prompt/${encodeURIComponent(prompt)}`);
    return await res.json();
}

export async function saveRecipe(recipe: RecipeRequestDto): Promise<RecipeResponseDto> {
    const res = await fetch(BASE_URL, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(recipe),
    });

    return await res.json();
}

export async function getAllRecipes(): Promise<RecipeResponseDto[]> {
    const res = await fetch(BASE_URL);
    return await res.json();
}
