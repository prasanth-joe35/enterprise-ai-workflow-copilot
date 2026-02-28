using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseAI.Application.DTOs
{
    public class CopilotResponseDto
    {
   
            public string Response { get; set; } = string.Empty;

            public int PromptTokens { get; set; }

            public int CompletionTokens { get; set; }

            public int TotalTokens => PromptTokens + CompletionTokens;
            public bool FromCache { get; set; }
            public decimal EstimatedCost { get; set; }



    }
}
