using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CiviqueAI.API.Services;

public class LLMService
{
    private readonly HttpClient _httpClient;

    public LLMService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        // Default to LM Studio local server
        _httpClient.BaseAddress = new Uri("http://localhost:1234/v1/"); 
        _httpClient.Timeout = TimeSpan.FromMinutes(5); // Increased for local LLM latency
    }

    public async Task<string> GetCompletionAsync(string systemPrompt, string userPrompt)
    {
        var requestBody = new
        {
            model = "local-model", // LM Studio often ignores this, but it's required
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            temperature = 0.7
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        
        try 
        {
            var response = await _httpClient.PostAsync("chat/completions", content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<OpenAIResponse>(json);
            
            return result?.Choices?.FirstOrDefault()?.Message?.Content ?? "Error: No response from LLM";
        }
        catch (Exception ex)
        {
            return $"Error communicating with LLM: {ex.Message}";
        }
    }

    private class OpenAIResponse
    {
        [JsonPropertyName("choices")]
        public List<Choice> Choices { get; set; }
    }

    private class Choice
    {
        [JsonPropertyName("message")]
        public Message Message { get; set; }
    }

    private class Message
    {
        [JsonPropertyName("content")]
        public string Content { get; set; }
    }
}
