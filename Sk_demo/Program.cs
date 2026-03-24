using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;

namespace Sk_demo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Add CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    builder => builder.WithOrigins("http://localhost:4200")
                                      .AllowAnyMethod()
                                      .AllowAnyHeader());
            });

            // Register ChatService and its HttpClient
            builder.Services.AddHttpClient<Sk_demo.Services.IChatService, Sk_demo.Services.ChatService>();
            builder.Services.AddHttpClient<Sk_demo.Services.IGrokService, Sk_demo.Services.GrokService>();

            // Configure Semantic Kernel
            builder.Services.AddScoped(sp => 
            {
                var kernelBuilder = Microsoft.SemanticKernel.Kernel.CreateBuilder();
                
                // Using Google Gemini for SK (Mapping to the logic used in ChatService)
                string geminiApiKey = "AIzaSyBeFV9u6H8Ffd1oo5xUfoPifHojtbrur8Q";
                kernelBuilder.AddGoogleAIGeminiChatCompletion(
                    modelId: "gemini-2.0-flash", 
                    apiKey: geminiApiKey);

                return kernelBuilder.Build();
            });

            builder.Services.AddScoped<Sk_demo.Services.IOnboardingService, Sk_demo.Services.OnboardingService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                app.UseHttpsRedirection();
            }

            // Use CORS before Authorization
            app.UseCors("AllowAngular");

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
