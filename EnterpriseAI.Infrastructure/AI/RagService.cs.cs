using EnterpriseAI.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EnterpriseAI.Infrastructure.AI
{
    public class RagService : IRagService
    {
        private readonly ILLMService _llmService;
        private readonly ILogger<RagService> _logger;

        private readonly List<(string Content, float[] Embedding)> _documents
            = new();

        public RagService(
            ILLMService llmService,
            ILogger<RagService> logger)
        {
            _llmService = llmService;
            _logger = logger;

            // Seed sample knowledge base
            SeedDocumentsAsync().GetAwaiter().GetResult();
        }

        private async Task SeedDocumentsAsync()
        {
            var docs = new[]
            {
                "Enterprise AI systems must include cost monitoring and token tracking.",
                "Caching reduces repeated LLM calls and improves performance.",
                "Azure OpenAI integrates with enterprise security and RBAC.",
                "RAG improves LLM accuracy by injecting domain context."
            };

            foreach (var doc in docs)
            {
                var embedding = await _llmService.GenerateEmbeddingAsync(doc);
                _documents.Add((doc, embedding));
            }

            _logger.LogInformation("RAG documents seeded successfully.");
        }

        public async Task<string?> RetrieveContextAsync(
            string query,
            CancellationToken cancellationToken = default)
        {
            var queryEmbedding = await _llmService.GenerateEmbeddingAsync(query);

            var scored = _documents
                .Select(d => new
                {
                    d.Content,
                    Score = CosineSimilarity(queryEmbedding, d.Embedding)
                })
                .OrderByDescending(x => x.Score)
                .Take(2)
                .Select(x => x.Content)
                .ToList();

            if (!scored.Any())
                return null;

            return string.Join(Environment.NewLine, scored);
        }

        private static float CosineSimilarity(float[] v1, float[] v2)
        {
            float dot = 0f;
            float mag1 = 0f;
            float mag2 = 0f;

            for (int i = 0; i < v1.Length; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += v1[i] * v1[i];
                mag2 += v2[i] * v2[i];
            }

            mag1 = (float)Math.Sqrt(mag1);
            mag2 = (float)Math.Sqrt(mag2);

            return dot / (mag1 * mag2 + 1e-8f);
        }
    }
}