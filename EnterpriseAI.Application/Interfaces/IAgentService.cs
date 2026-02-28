using System.Threading;
using System.Threading.Tasks;
using EnterpriseAI.Domain.Entities;

namespace EnterpriseAI.Application.Interfaces
{
    public interface IAgentService
    {
        Task<AgentTask>
            ExecuteAsync(
                AgentTask task,
                CancellationToken cancellationToken = default);
    }
}