using EnterpriseAI.Application.Agents;
using EnterpriseAI.Application.Interfaces;
using EnterpriseAI.Domain.ValueObjects;
using System.Threading;
using System.Threading.Tasks;

namespace EnterpriseAI.Infrastructure.Agents
{
    public abstract class BaseAgent : IAgent
    {
        protected readonly ILLMService _llmService;
        protected readonly IRagService _ragService;

        protected BaseAgent(
            ILLMService llmService,
            IRagService ragService)
        {
            _llmService = llmService;
            _ragService = ragService;
        }

        public abstract string Name { get; }

        protected abstract string BuildSystemPrompt();

        public async Task<(string Response, TokenUsage Usage)> ExecuteAsync(
            string userQuery,
            CancellationToken cancellationToken = default)
        {
            var context = await _ragService
                .RetrieveContextAsync(userQuery, cancellationToken);

            var systemPrompt = BuildSystemPrompt();

            var finalPrompt = string.IsNullOrWhiteSpace(context)
                ? $"{systemPrompt}\n\nUser Query:\n{userQuery}"
                : $"{systemPrompt}\n\nContext:\n{context}\n\nUser Query:\n{userQuery}";

            var (response, usage) = await _llmService
                .GenerateAsync(finalPrompt, cancellationToken);

            return (response,usage);
        }
    }
}