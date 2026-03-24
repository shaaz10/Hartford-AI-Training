using System.Text;
using System.Text.Json;

public class GeminiService
{
    private readonly HttpClient _http = new HttpClient();

    private string apiKey = "AIzaSyBeFV9u6H8Ffd1oo5xUfoPifHojtbrur8Q";

    public async Task<string> AnalyzeDocument(string text)
    {
        var prompt = $@"
You are a document intelligence system.

Analyze the document and return:

1. Summary
2. Key Points
3. Important Entities
4. Risks or warnings
5. Important numbers or facts

Document:
{text}
";

        var body = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(body);

        var response = await _http.PostAsync(
            $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}",
            new StringContent(json, Encoding.UTF8, "application/json")
        );

        var result = await response.Content.ReadAsStringAsync();

        return result;
    }
}