using System.Threading;
using System.Threading.Tasks;
using EnterpriseAI.Domain.ValueObjects;

namespace EnterpriseAI.Application.Interfaces
{
    public interface ICostTracker
    {
        Task TrackAsync(
            TokenUsage usage,
            CancellationToken cancellationToken = default);
    }
}