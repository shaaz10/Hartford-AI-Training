using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var apiKey = "AIzaSyBeFV9u6H8Ffd1oo5xUfoPifHojtbrur8Q";

        var httpClient = new HttpClient();

        string? userInput;

        do
        {
            Console.Write("User > ");
            userInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput))
                continue;

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = userInput }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);

            var response = await httpClient.PostAsync(
    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}",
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

                    Console.WriteLine("Assistant > " + text);
                }
                else
                {
                    Console.WriteLine("Gemini API returned an error:");
                    Console.WriteLine(result);
                }
            }
            catch
            {
                Console.WriteLine("Failed to parse response:");
                Console.WriteLine(result);
            }

        } while (userInput != null);
    }
}