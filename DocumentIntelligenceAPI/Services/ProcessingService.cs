using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocumentIntelligenceAPI.Models;
using DocumentIntelligenceAPI.Utils;

namespace DocumentIntelligenceAPI.Services;

public class ProcessingService
{
    private static readonly ConcurrentDictionary<string, JobStatus> _jobs = new();
    private readonly GeminiService _gemini;
    private readonly ILogger<ProcessingService> _logger;

    public ProcessingService(GeminiService gemini, ILogger<ProcessingService> logger)
    {
        _gemini = gemini;
        _logger = logger;
    }

    public string CreateJob(string fileName)
    {
        var jobId = Guid.NewGuid().ToString("N");
        var job = new JobStatus
        {
            JobId = jobId,
            FileName = fileName,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };
        _jobs[jobId] = job;
        return jobId;
    }

    public JobStatus? GetJobStatus(string jobId) => _jobs.TryGetValue(jobId, out var job) ? job : null;

    public async Task ProcessDocumentAsync(string jobId, string filePath)
    {
        if (!_jobs.TryGetValue(jobId, out var job)) return;

        job.Status = "Processing";

        try
        {
            _logger.LogInformation("Processing jobId: {JobId}, file: {FileName}", jobId, filePath);
            
            // Phase 3: Gemini Integration & Structured Extraction
            var text = PdfReader.ExtractText(filePath);
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new Exception("Could not extract any text from the PDF.");
            }

            var extractionJson = await _gemini.AnalyzeDocumentAsync(text);
            
            // Convert to JSON object
            var result = JsonSerializer.Deserialize<ExtractionResult>(extractionJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new ExtractionResult();

            // Phase 4: Validation Layer
            ValidateResult(result);

            job.Result = result;
            job.Status = "Completed";
            _logger.LogInformation("Job completed successfully: {JobId}", jobId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing jobId: {JobId}", jobId);
            job.Status = "Failed";
            job.ErrorMessage = ex.Message;
        }
        finally
        {
            // Clean up: delete the temporary file after processing
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }

    private void ValidateResult(ExtractionResult result)
    {
        // Name validation
        if (string.IsNullOrWhiteSpace(result.Name))
        {
            result.ValidationErrors.Add("Name is required.");
        }

        // Policy Number validation: Simple alphanumeric check
        if (string.IsNullOrWhiteSpace(result.Policy_Number))
        {
            result.ValidationErrors.Add("Policy number is missing.");
        }
        else if (!Regex.IsMatch(result.Policy_Number, @"^[a-zA-Z0-9]+$"))
        {
            // Simple validation rule
            _logger.LogWarning("Invalid policy number format: {PN}", result.Policy_Number);
        }

        // Date validation
        if (!DateTime.TryParse(result.Date, out _))
        {
            result.ValidationErrors.Add("Invalid date format.");
        }

        result.IsValid = result.ValidationErrors.Count == 0;
    }
}
