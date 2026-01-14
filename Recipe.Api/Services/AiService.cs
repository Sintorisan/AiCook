using System.Text.Json;
using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using Recipe.Api.Models;

namespace Recipe.Api.Services;

public class AiService
{
  private ChatClient? _chatClient { get; set; }
  private ChatCompletionOptions? _options { get; set; }

  private readonly string ENDPOINT;
  private readonly string API_KEY;
  private readonly string CHAT_CLIENT;

  public AiService()
  {
    ENDPOINT = Environment.GetEnvironmentVariable("AZURE_ENDPOINT")!;
    API_KEY = Environment.GetEnvironmentVariable("AZURE_API_KEY")!;
    CHAT_CLIENT = Environment.GetEnvironmentVariable("AZURE_CHAT_CLIENT")!;

    PrepareModel();
  }
  public async Task<AiRecipe> GenerateRecipe(string request)
  {
    var messages = new List<ChatMessage>
    {
      new SystemChatMessage("You are a traditional, world-famous cook. Always return a recipe as a valid JSON matching the provided schema."),
      new UserChatMessage(request),
    };

    var response = await _chatClient!.CompleteChatAsync(messages, _options);
    var json = response.Value.Content[0].Text;

    var result = JsonSerializer.Deserialize<AiRecipe>(json, new JsonSerializerOptions
    {
      PropertyNameCaseInsensitive = true,
    });

    return result ?? new(); ;
  }

  private void PrepareModel()
  {
    _chatClient = new AzureOpenAIClient(
      new Uri(ENDPOINT),
      new AzureKeyCredential(API_KEY)
      ).GetChatClient(CHAT_CLIENT);

    CreateOptions();
  }

  private void CreateOptions()
  {
    string jsonSchema = @"{
  ""$schema"": ""https://json-schema.org/draft/2020-12/schema"",
  ""title"": ""AiRecipe without IDs"",
  ""type"": ""object"",
  ""description"": ""A structured recipe containing a name, category, and a list of steps with ingredients."",
  ""properties"": {
    ""Name"": {
      ""type"": ""string"",
      ""minLength"": 1,
      ""description"": ""The name of the recipe.""
    },
    ""Category"": {
      ""type"": ""string"",
      ""minLength"": 1,
      ""description"": ""The category or type of the dish (e.g., breakfast, dessert, vegan).""
    },
    ""Steps"": {
      ""type"": ""array"",
      ""minItems"": 1,
      ""description"": ""A list of step-by-step instructions required to make the recipe."",
      ""items"": {
        ""type"": ""object"",
        ""description"": ""A single instruction step containing a direction and its ingredient list."",
        ""properties"": {
          ""StepDir"": {
            ""type"": ""string"",
            ""minLength"": 1,
            ""description"": ""A written explanation of what to do in this step.""
          },
          ""Ingredients"": {
            ""type"": ""array"",
            ""minItems"": 1,
            ""description"": ""A list of ingredients required for this specific step."",
            ""items"": {
              ""type"": ""object"",
              ""description"": ""An ingredient used in the step."",
              ""properties"": {
                ""Name"": {
                  ""type"": ""string"",
                  ""minLength"": 1,
                  ""description"": ""The name of the ingredient (e.g., flour, sugar, olive oil).""
                },
                ""Measurement"": {
                  ""type"": ""string"",
                  ""minLength"": 1,
                  ""description"": ""How much of the ingredient should be used (e.g., 1 tbsp, 200 ml, 1dl, 200gr).""
                }
              },
              ""required"": [""Name"", ""Measurement""],
              ""additionalProperties"": false
            }
          }
        },
        ""required"": [""StepDir"", ""Ingredients""],
        ""additionalProperties"": false
      }
    }
  },
  ""required"": [""Name"", ""Category"", ""Steps""],
  ""additionalProperties"": false
}";

    BinaryData schemaData = BinaryData.FromString(jsonSchema);

    var responseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
      jsonSchemaFormatName: "RecipeModel",
      jsonSchema: schemaData,
      jsonSchemaFormatDescription: "Creates recipe based on a prompt"
    );

    _options = new ChatCompletionOptions
    {
      ResponseFormat = responseFormat,
    };
  }
}