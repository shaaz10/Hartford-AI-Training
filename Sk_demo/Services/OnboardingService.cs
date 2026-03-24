using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Sk_demo.Models;

namespace Sk_demo.Services
{
    public interface IOnboardingService
    {
        Task<string> GenerateOnboardingSummaryAsync(ClientProfile profile);
    }

    public class OnboardingService : IOnboardingService
    {
        private readonly Kernel _kernel;

        public OnboardingService(Kernel kernel)
        {
            _kernel = kernel;
        }

        public async Task<string> GenerateOnboardingSummaryAsync(ClientProfile profile)
        {
            // Task 2: Create PromptTemplate
            string promptTemplateText = @"
Generate a professional client onboarding summary with the following details:
Client Name: {{$clientName}}
Industry: {{$industry}}
Services: {{$services}}
Region: {{$region}}
Tier: {{$tier}}

The summary should include:
1. A welcome message.
2. An overview of the value we will provide.
3. Next steps for implementation.

Keep it professional, encouraging, and clear.";

            // Task 3: Map Variables
            var arguments = new KernelArguments
            {
                { "clientName", profile.ClientName },
                { "industry", profile.Industry },
                { "services", profile.Services },
                { "region", profile.Region },
                { "tier", profile.Tier }
            };

            // Task 4: Generate Prompt and Send using Kernel
            var result = await _kernel.InvokePromptAsync(promptTemplateText, arguments);

            return result?.ToString() ?? "Failed to generate summary.";
        }
    }
}
