using Microsoft.AspNetCore.Mvc;
using DocumentIntelligenceAPI.Services;
using DocumentIntelligenceAPI.Models;

namespace DocumentIntelligenceAPI.Controllers;

[ApiController]
[Route("api/document")]
public class DocumentController : ControllerBase
{
    private readonly ProcessingService _processing;

    public DocumentController(ProcessingService processing)
    {
        _processing = processing;
    }

    /// <summary>
    /// Phase 2: File Upload API & Phase 5: Async Processing
    /// </summary>
    /// <param name="file">PDF / Image</param>
    /// <returns>Job ID</returns>
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        // Phase 2: Accept PDF / Image
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        var extension = Path.GetExtension(file.FileName).ToLower();
        if (extension != ".pdf")
        {
            // Bonus Phase 2: Restrict file types
            return BadRequest("Only PDF files are supported for extraction.");
        }

        // Bonus Phase 2: Add file size validation (max 10MB)
        if (file.Length > 10 * 1024 * 1024)
            return BadRequest("File size exceeds 10MB limit.");

        // Phase 2 & 5: Save file locally or memory
        var tempDir = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        Directory.CreateDirectory(tempDir);
        var path = Path.Combine(tempDir, $"{Guid.NewGuid()}{extension}");

        using (var stream = new FileStream(path, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Phase 5: Implement async job
        var jobId = _processing.CreateJob(file.FileName);
        
        // Start background extraction without blocking
        _ = Task.Run(() => _processing.ProcessDocumentAsync(jobId, path));

        // Return Job ID
        return Ok(new { jobId }); 
    }

    /// <summary>
    /// Phase 5: Job Status Endpoint
    /// </summary>
    [HttpGet("status/{jobId}")]
    public IActionResult GetStatus(string jobId)
    {
        var job = _processing.GetJobStatus(jobId);
        if (job == null) return NotFound("Job not found.");
        return Ok(job);
    }

    /// <summary>
    /// Phase 6: Multi-Document Support
    /// </summary>
    [HttpPost("upload-multiple")]
    public async Task<IActionResult> UploadMultiple(List<IFormFile> files)
    {
        if (files == null || files.Count == 0) return BadRequest("No files uploaded");

        var jobIds = new List<string>();
        foreach (var file in files)
        {
            var tempDir = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            Directory.CreateDirectory(tempDir);
            var path = Path.Combine(tempDir, $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}");

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var jobId = _processing.CreateJob(file.FileName);
            _ = Task.Run(() => _processing.ProcessDocumentAsync(jobId, path));
            jobIds.Add(jobId);
        }

        return Ok(new { jobIds });
    }
}
