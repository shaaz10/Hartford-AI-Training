namespace Document_intelli_demo_api.Processing;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/document")]
public class DocumentController : ControllerBase
{
    private readonly GeminiService _gemini;

    public DocumentController(GeminiService gemini)
    {
        _gemini = gemini;
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> Analyze(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File missing");

        var filePath = Path.Combine("Uploads", file.FileName);

        Directory.CreateDirectory("Uploads");

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var text = PdfReader.ExtractText(filePath);

        var result = await _gemini.AnalyzeDocument(text);

        return Ok(result);
    }
}