using System;
using System.Threading;
using System.Threading.Tasks;
using EnterpriseAI.Application.Interfaces;
using EnterpriseAI.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace EnterpriseAI.Infrastructure.CostTracking
{
    public class CostTrackerService : ICostTracker
    {
        private readonly ILogger<CostTrackerService> _logger;

        // Example pricing for gpt-4o-mini (approximate)
        private const decimal InputCostPer1K = 0.00015m;
        private const decimal OutputCostPer1K = 0.00060m;

        public CostTrackerService(ILogger<CostTrackerService> logger)
        {
            _logger = logger;
        }

        public Task TrackAsync(
            TokenUsage usage,
            CancellationToken cancellationToken = default)
        {
            var inputCost = (usage.PromptTokens / 1000m) * InputCostPer1K;
            var outputCost = (usage.CompletionTokens / 1000m) * OutputCostPer1K;
            var totalCost = inputCost + outputCost;

            _logger.LogInformation(
                "LLM Usage - PromptTokens: {PromptTokens}, CompletionTokens: {CompletionTokens}, EstimatedCost: ${Cost}",
                usage.PromptTokens,
                usage.CompletionTokens,
                totalCost);

            return Task.CompletedTask;
        }
    }
}