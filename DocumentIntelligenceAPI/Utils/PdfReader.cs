using UglyToad.PdfPig;

namespace DocumentIntelligenceAPI.Utils;

public class PdfReader
{
    public static string ExtractText(string path)
    {
        using var pdf = PdfDocument.Open(path);

        var text = "";

        foreach (var page in pdf.GetPages())
        {
            text += page.Text;
        }

        return text;
    }
}
