using System.Threading;
using System.Threading.Tasks;
using EnterpriseAI.Domain.ValueObjects;

namespace EnterpriseAI.Application.Interfaces
{
    public interface ILLMService
    {
        Task<(string Response, TokenUsage Usage)>
            GenerateAsync(string prompt, CancellationToken cancellationToken = default);

        Task<float[]> GenerateEmbeddingAsync(
        string input,
        CancellationToken cancellationToken = default);

    }
}