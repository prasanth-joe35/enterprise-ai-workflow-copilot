using EnterpriseAI.Application.Agents;
using System.ComponentModel.DataAnnotations;

namespace EnterpriseAI.Application.DTOs
{
    public class CopilotRequestDto
    {
        [Required]
        [MinLength(3)]
        public string Query { get; set; } = string.Empty;
        public AgentType AgentType { get; set; } = AgentType.Default;
        public decimal EstimatedCost { get; set; }
    }
}