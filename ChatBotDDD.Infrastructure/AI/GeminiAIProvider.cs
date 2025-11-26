using System.Net.Http.Json;
using ChatBotDDD.Domain.Interface;

namespace ChatBotDDD.Infrastructure.AI;

public class GeminiAIProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiAIProvider(string apiKey)
    {
        _apiKey = apiKey;
        _httpClient = new HttpClient();
    }

    public async Task<string> GenerateResponseAsync(string prompt)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-pro:generateContent?key={_apiKey}";

        var request = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var response = await _httpClient.PostAsJsonAsync(url, request);

        if (!response.IsSuccessStatusCode)
        {
            string errorBody = await response.Content.ReadAsStringAsync();
            return $"Error de Gemini: {response.StatusCode}\nDetalles: {errorBody}";
        }

        var json = await response.Content.ReadFromJsonAsync<GeminiResponse>();
        return json?.Candidates?[0]?.Content?.Parts?[0]?.Text
               ?? "No se pudo interpretar la respuesta de Gemini.";
    }

    private class GeminiResponse
    {
        public Candidate[]? Candidates { get; set; }
    }

    private class Candidate
    {
        public Content? Content { get; set; }
    }

    private class Content
    {
        public Part[]? Parts { get; set; }
    }

    private class Part
    {
        public string? Text { get; set; }
    }
}