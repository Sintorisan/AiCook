import { useEffect, useState } from "react";
import { getAllRecipes, promptRecipe, saveRecipe, type RecipeResponseDto } from "./api/recipes";

export default function App() {
    const [prompt, setPrompt] = useState("");
    const [generated, setGenerated] = useState<RecipeResponseDto | null>(null);
    const [isLoading, setIsLoading] = useState(false);
    const [saveMessage, setSaveMessage] = useState("");
    const [recipes, setRecipes] = useState<RecipeResponseDto[]>([]);
    const [expandedRecipes, setExpandedRecipes] = useState<Record<string, boolean>>({});

    useEffect(() => {
        getAllRecipes().then(setRecipes);
    }, []);

    const recipesByCategory = recipes.reduce((groups, r) => {
        if (!groups[r.category]) groups[r.category] = [];
        groups[r.category].push(r);
        return groups;
    }, {} as Record<string, RecipeResponseDto[]>);

    function toggleExpand(id: string) {
        setExpandedRecipes((prev) => ({
            ...prev,
            [id]: !prev[id],
        }));
    }

    async function handleGenerate() {
        setIsLoading(true);
        setSaveMessage("");
        const res = await promptRecipe(prompt);
        setGenerated(res);
        setIsLoading(false);
    }

    async function handleSave() {
        if (!generated) return;

        const { name, category, steps } = generated;
        await saveRecipe({ name, category, steps });

        const updated = await getAllRecipes();
        setRecipes(updated);

        setSaveMessage("Recipe saved successfully!");
    }

    return (
        <div className="container">
            <h1>⚡ AI Recipe Generator</h1>

            <div className="card">
                <h2>Generate a Recipe</h2>
                <p className="text-muted">Describe what you want and let the AI cook.</p>

                <textarea
                    value={prompt}
                    placeholder="[Input] Describe your recipe..."
                    onChange={(e) => setPrompt(e.target.value)}
                />

                <button
                    onClick={handleGenerate}
                    disabled={!prompt || isLoading}
                    style={{ marginTop: "0.8rem" }}
                >
                    {isLoading ? "Running..." : "Generate"}
                </button>
            </div>

            {generated && (
                <div className="card" style={{ marginTop: "2rem" }}>
                    <h2>{generated.name}</h2>
                    <p>
                        <strong>Category:</strong> {generated.category}
                    </p>

                    <h3>Steps</h3>
                    <ol>
                        {generated.steps.map((s, i) => (
                            <li key={i} style={{ marginBottom: "1rem" }}>
                                <p>
                                    <strong>{s.stepDir}</strong>
                                </p>
                                <ul>
                                    {s.ingredients.map((ing, idx) => (
                                        <li key={idx}>
                                            {ing.name} — <em>{ing.measurement}</em>
                                        </li>
                                    ))}
                                </ul>
                            </li>
                        ))}
                    </ol>

                    <button onClick={handleSave}>Save Recipe</button>
                    {saveMessage && (
                        <p style={{ color: "#33ff66", marginTop: "0.5rem" }}>{saveMessage}</p>
                    )}
                </div>
            )}

            <h2 style={{ marginTop: "3rem" }}>📁 Saved Recipes</h2>

            {Object.entries(recipesByCategory).map(([category, items]) => (
                <div key={category} className="category-block">
                    <div className="category-title">{category}</div>

                    <ul>
                        {items.map((r) => {
                            const open = expandedRecipes[r.id];

                            return (
                                <li key={r.id} className="card" style={{ cursor: "pointer" }}>
                                    <div
                                        style={{
                                            display: "flex",
                                            justifyContent: "space-between",
                                            alignItems: "center",
                                        }}
                                        onClick={() => toggleExpand(r.id)}
                                    >
                                        <strong>{r.name}</strong>
                                        <span className="arrow">{open ? "▲" : "▼"}</span>
                                    </div>

                                    {open && (
                                        <div style={{ marginTop: "1rem" }}>
                                            <h4>Steps</h4>
                                            <ol>
                                                {r.steps.map((s, i) => (
                                                    <li key={i} style={{ marginBottom: "1rem" }}>
                                                        <p>
                                                            <strong>{s.stepDir}</strong>
                                                        </p>
                                                        <ul>
                                                            {s.ingredients.map((ing, idx) => (
                                                                <li key={idx}>
                                                                    {ing.name} —{" "}
                                                                    <em>{ing.measurement}</em>
                                                                </li>
                                                            ))}
                                                        </ul>
                                                    </li>
                                                ))}
                                            </ol>
                                        </div>
                                    )}
                                </li>
                            );
                        })}
                    </ul>
                </div>
            ))}
        </div>
    );
}
