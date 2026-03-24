using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sk_demo.Services
{
    public interface IGrokService
    {
        Task<string> GenerateContentAsync(string message);
    }

    public class GrokService : IGrokService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "YOUR_XAI_API_KEY";

        public GrokService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateContentAsync(string message)
        {
            var requestBody = new
            {
                messages = new List<object>
                {
                    new { role = "system", content = "You are a helpful assistant." },
                    new { role = "user", content = message }
                },
                model = "grok-4.20-beta-latest-non-reasoning", // Changed to grok-beta as grok-4-1-fast may not be accessible
                stream = false,
                temperature = 0
            };

            var json = JsonSerializer.Serialize(requestBody);
            
            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.x.ai/v1/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Grok API returned an error: {result}");
            }

            try
            {
                var doc = JsonDocument.Parse(result);
                var text = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                return text ?? string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to parse Grok response: {result}", ex);
            }
        }
    }
}
