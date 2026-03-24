using System.Text.Json.Serialization;

namespace DocumentIntelligenceAPI.Models;

public class ExtractionResult
{
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("policy_number")]
    public string Policy_Number { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public bool IsValid { get; set; }
    public List<string> ValidationErrors { get; set; } = new();
}

public class JobStatus
{
    public string JobId { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Processing, Completed, Failed
    public string? ErrorMessage { get; set; }
    public ExtractionResult? Result { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? FileName { get; set; }
}
