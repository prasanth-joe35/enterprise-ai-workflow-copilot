using EnterpriseAI.Application.Interfaces;
using EnterpriseAI.Domain.ValueObjects;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using OpenAI.Embeddings;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EnterpriseAI.Infrastructure.AI
{
    public class OpenAIService : ILLMService
    {
        private readonly ChatClient _chatClient;
        private readonly OpenAISettings _settings;

        public OpenAIService(IOptions<OpenAISettings> settings)
        {
            _settings = settings.Value;

            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                _chatClient = null!;
                return;
            }

            _chatClient = new ChatClient(_settings.Model, _settings.ApiKey);
        }

        public async Task<(string Response, TokenUsage Usage)> GenerateAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                return ("OpenAI API key is not configured. Please set the API key in configuration.",
                        new TokenUsage(0, 0));
            }

            var messages = new[]
            {
                ChatMessage.CreateUserMessage(prompt)
            };

            var completion = await _chatClient.CompleteChatAsync(
                messages,
                new ChatCompletionOptions
                {
                    MaxOutputTokenCount = 300
                },
                cancellationToken: cancellationToken);

            var responseText = completion.Value.Content[0].Text;


            var usage = new TokenUsage(
                completion.Value.Usage.InputTokenCount,
                completion.Value.Usage.OutputTokenCount);

            return (responseText, usage);
        }

        public async Task<float[]> GenerateEmbeddingAsync(
            string input,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
                throw new InvalidOperationException("OpenAI API key is not configured.");

            var embeddingClient = new EmbeddingClient(
                "text-embedding-3-small",
                _settings.ApiKey);

            var response = await embeddingClient.GenerateEmbeddingAsync(
                input,
                cancellationToken: cancellationToken);

            // Fix: Access the embedding data correctly based on the OpenAIEmbedding type
            var embedding = response.Value.ToFloats().ToArray();

            return embedding;
        }
    }
}