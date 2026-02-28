using EnterpriseAI.Application.Agents;
using EnterpriseAI.Application.Interfaces;

namespace EnterpriseAI.Infrastructure.Agents
{
    public class RiskAnalysisAgent : BaseAgent
    {
        public RiskAnalysisAgent(
            ILLMService llmService,
            IRagService ragService)
            : base(llmService, ragService)
        {
        }

        public override string Name => "RiskAnalysisAgent";

        protected override string BuildSystemPrompt()
        {
            return "You are an enterprise AI risk analyst. " +
                   "Identify risks, potential impacts, and mitigation strategies concisely.";
        }
    }
}