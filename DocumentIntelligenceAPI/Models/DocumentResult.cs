namespace DocumentIntelligenceAPI.Models;

public class DocumentResult
{
    public string? Summary { get; set; }
    public string? KeyPoints { get; set; }
    public string? Entities { get; set; }
    public string? Risks { get; set; }
}
