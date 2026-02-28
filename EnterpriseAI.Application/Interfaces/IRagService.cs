using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EnterpriseAI.Domain.Entities;

namespace EnterpriseAI.Application.Interfaces
{
    public interface IRagService
    {
 
            Task<string?> RetrieveContextAsync(
                string query,
                CancellationToken cancellationToken = default);
        
    }
}