using System;

namespace EnterpriseAI.Domain.ValueObjects
{
    public sealed record TokenUsage(int PromptTokens, int CompletionTokens)
    {
        public decimal CalculateCost(decimal inputRatePer1K, decimal outputRatePer1K)
        {
            var inputCost = (PromptTokens / 1000m) * inputRatePer1K;
            var outputCost = (CompletionTokens / 1000m) * outputRatePer1K;

            return Math.Round(inputCost + outputCost, 8);
        }
    }
}