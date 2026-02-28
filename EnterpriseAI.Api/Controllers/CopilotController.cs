using EnterpriseAI.Application.DTOs;
using EnterpriseAI.Application.Interfaces;
using EnterpriseAI.Application.UseCases;
using Microsoft.AspNetCore.Mvc;
using EnterpriseAI.Infrastructure.AI;
using Microsoft.Extensions.Options;
using System.Runtime;
using System.Threading;
using System.Threading.Tasks;

namespace EnterpriseAI.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CopilotController : ControllerBase
    {
        private readonly AskCopilotUseCase _askCopilotUseCase;
        private readonly OpenAISettings _settings;


        public CopilotController(AskCopilotUseCase askCopilotUseCase, IOptions<OpenAISettings> options)
        {
            _askCopilotUseCase = askCopilotUseCase;
            _settings = options.Value;

        }

        [HttpPost]
        public async Task<IActionResult> Ask( [FromBody] CopilotRequestDto request, CancellationToken cancellationToken)
        {
            var (response, usage, fromCache) = await _askCopilotUseCase.ExecuteAsync( request.Query,
                                                                                  request.AgentType,
                                                                                cancellationToken);

            decimal cost = 0;

            if (!fromCache)
            {
                var inputCost = (usage.PromptTokens / 1000m) * _settings.InputPricePer1K;
                var outputCost = (usage.CompletionTokens / 1000m) * _settings.OutputPricePer1K;

                cost = Math.Round(inputCost + outputCost, 8);
            }
            return Ok(new CopilotResponseDto
            {
                Response = response,
                PromptTokens = usage.PromptTokens,
                CompletionTokens = usage.CompletionTokens,
                EstimatedCost = cost,
                FromCache = fromCache
            });
        }
    }
}