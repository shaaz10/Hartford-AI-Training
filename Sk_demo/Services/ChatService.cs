using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sk_demo.Services
{
    public interface IChatService
    {
        Task<string> GenerateContentAsync(string message);
    }

    public class ChatService : IChatService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "AIzaSyBeFV9u6H8Ffd1oo5xUfoPifHojtbrur8Q";

        public ChatService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateContentAsync(string message)
        {
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = message }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var response = await _httpClient.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();

            try
            {
                var doc = JsonDocument.Parse(result);

                if (doc.RootElement.TryGetProperty("candidates", out var candidates))
                {
                    var text = candidates[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    return text ?? string.Empty;
                }
                else
                {
                    throw new Exception($"Gemini API returned an error: {result}");
                }
            }
            catch (Exception ex) when (ex is not JsonException)
            {
                throw;
            }
            catch (JsonException)
            {
                throw new Exception($"Failed to parse response: {result}");
            }
        }
    }
}
