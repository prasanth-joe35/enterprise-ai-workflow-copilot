using EnterpriseAI.Application.Agents;
using EnterpriseAI.Application.Interfaces;
using EnterpriseAI.Domain.ValueObjects;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace EnterpriseAI.Application.UseCases
{
    public class AskCopilotUseCase
    {
        private readonly IAgentFactory _agentFactory;
        private readonly ICacheService _cacheService;
        private readonly ILogger<AskCopilotUseCase> _logger;


        public AskCopilotUseCase(
            IAgentFactory agentFactory,
            ICacheService cacheService,
            ILogger<AskCopilotUseCase> logger)
        {
            _agentFactory = agentFactory;
            _cacheService = cacheService;
            _logger = logger;
        }


        public async Task<(string Response, TokenUsage Usage, bool FromCache)> ExecuteAsync(string userQuery,
                                                                                           AgentType agentType = AgentType.Default,
                                                                                             CancellationToken cancellationToken = default)
        {
            var cacheKey = $"{agentType}:{userQuery}";

            var cached = await _cacheService
                .GetAsync<(string, TokenUsage)?>(cacheKey, cancellationToken);

            if (cached != null)
            {
                _logger.LogInformation("Cache HIT for key: {Key}", cacheKey);

                var (cachedResponse, _) = cached.Value;

                return (cachedResponse, new TokenUsage(0, 0), true);
            }

            _logger.LogInformation("Cache MISS for key: {Key}", cacheKey);

            var agent = _agentFactory.GetAgent(agentType);

            var result = await agent.ExecuteAsync(userQuery, cancellationToken);

            await _cacheService
                .SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);

            return (result.Response, result.Usage, false);
        }


    }
}