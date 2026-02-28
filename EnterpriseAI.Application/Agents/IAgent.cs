using EnterpriseAI.Domain.ValueObjects;
using System.Threading;
using System.Threading.Tasks;

namespace EnterpriseAI.Application.Agents
{
    public interface IAgent
    {
        string Name { get; }

        Task<(string Response, TokenUsage Usage)> ExecuteAsync(
            string userQuery,
            CancellationToken cancellationToken = default);

    }
}