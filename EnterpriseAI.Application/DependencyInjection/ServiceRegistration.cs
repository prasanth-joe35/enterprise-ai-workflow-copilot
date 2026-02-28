using Microsoft.Extensions.DependencyInjection;
using EnterpriseAI.Application.UseCases;

namespace EnterpriseAI.Application.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            // Register Use Cases
            services.AddScoped<AskCopilotUseCase>();

            return services;
        }
    }
}