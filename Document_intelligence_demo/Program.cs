var pdfPath =@"C:\Users\Lenovo\Desktop\Agentic_AI_Training\Semantic_Kernel_demo\Document_intelligence_demo\Documents\sample-doc.pdf";

Console.WriteLine("Reading document...");

var text = PdfReader.ExtractText(pdfPath);

Console.WriteLine("Sending to Gemini for analysis...");

var gemini = new GeminiService();

var result = await gemini.AnalyzeDocument(text);

Console.WriteLine("------ DOCUMENT INTELLIGENCE RESULT ------");

Console.WriteLine(result);