using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DocumentIntelligenceAPI.Services;

public class GeminiService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<GeminiService> _logger;

    public GeminiService(HttpClient http, IConfiguration config, ILogger<GeminiService> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    public async Task<string> AnalyzeDocumentAsync(string text, string? promptOverride = null)
    {
        var apiKey = _config["Gemini:ApiKey"];
        var model = _config["Gemini:Model"] ?? "gemini-2.0-flash";

        var prompt = promptOverride ?? """
        Extract the following information from the text:
        - Name
        - Policy Number
        - Date

        Return the result ONLY as a raw JSON object with these keys: "name", "policy_number", "date", "confidence".
        The "confidence" should be a number between 0 and 1 representing your certainty.
        
        Text:
        """;

        var fullPrompt = $"{prompt}\n\n{text}";

        var body = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = fullPrompt }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(body);
        var requestUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";
        
        var response = await _http.PostAsync(
            requestUrl,
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError("Gemini API error: {StatusCode} - {Error}", response.StatusCode, errorContent);
            throw new Exception($"Gemini API error: {response.StatusCode}");
        }

        var result = await response.Content.ReadAsStringAsync();
        
        using var doc = JsonDocument.Parse(result);
        if (doc.RootElement.TryGetProperty("candidates", out var candidates) && 
            candidates.GetArrayLength() > 0)
        {
            var rawText = candidates[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            // Extract JSON block if Gemini wraps it in markdown
            if (rawText != null)
            {
                var match = Regex.Match(rawText, @"\{.*\}", RegexOptions.Singleline);
                return match.Success ? match.Value : rawText;
            }
        }

        throw new Exception("No valid response from Gemini.");
    }
}
