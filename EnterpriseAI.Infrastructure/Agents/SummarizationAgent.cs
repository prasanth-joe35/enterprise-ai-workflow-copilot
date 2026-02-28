using EnterpriseAI.Application.Agents;
using EnterpriseAI.Application.Interfaces;

namespace EnterpriseAI.Infrastructure.Agents
{
    public class SummarizationAgent : BaseAgent
    {
        public SummarizationAgent(
            ILLMService llmService,
            IRagService ragService)
            : base(llmService, ragService)
        {
        }

        public override string Name => "SummarizationAgent";

        protected override string BuildSystemPrompt()
        {
            return "You are an enterprise AI assistant. " +
                   "Provide concise and structured summaries.";
        }
    }
}