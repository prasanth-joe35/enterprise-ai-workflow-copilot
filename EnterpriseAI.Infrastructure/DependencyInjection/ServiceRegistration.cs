using EnterpriseAI.Application.Agents;
using EnterpriseAI.Application.Interfaces;
using EnterpriseAI.Infrastructure.Agents;
using EnterpriseAI.Infrastructure.AI;
using EnterpriseAI.Infrastructure.Caching;
using EnterpriseAI.Infrastructure.CostTracking;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseAI.Infrastructure.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Bind OpenAI settings from configuration
            services.Configure<OpenAISettings>(
                configuration.GetSection("OpenAI"));

            // Memory cache
            services.AddMemoryCache();


            // Register LLM implementation
            services.AddScoped<ILLMService, OpenAIService>();

            // Caching service
            services.AddScoped<ICacheService, InMemoryCacheService>();

            // Cost tracking service
            services.AddScoped<ICostTracker, CostTrackerService>();

            services.AddScoped<IRagService, RagService>();
            services.AddScoped<IAgent, RiskAnalysisAgent>();
            services.AddScoped<IAgent, SummarizationAgent>();
            services.AddScoped<IAgentFactory, AgentFactory>();

            return services;
        }
    }
}