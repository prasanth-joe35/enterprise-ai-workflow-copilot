using EnterpriseAI.Application.Agents;
using System;
using System.Collections.Generic;

namespace EnterpriseAI.Infrastructure.Agents
{
    public class AgentFactory : IAgentFactory
    {
        private readonly IDictionary<AgentType, IAgent> _agents;

        public AgentFactory(
            IEnumerable<IAgent> agents)
        {
            _agents = new Dictionary<AgentType, IAgent>();

            foreach (var agent in agents)
            {
                switch (agent.Name)
                {
                    case "RiskAnalysisAgent":
                        _agents[AgentType.RiskAnalysis] = agent;
                        break;

                    case "SummarizationAgent":
                        _agents[AgentType.Summarization] = agent;
                        break;

                    default:
                        _agents[AgentType.Default] = agent;
                        break;
                }
            }
        }

        public IAgent GetAgent(AgentType agentType)
        {
            if (_agents.TryGetValue(agentType, out var agent))
                return agent;

            throw new ArgumentException($"Agent type {agentType} not registered.");
        }
    }
}