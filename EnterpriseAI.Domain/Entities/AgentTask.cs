using System;
using EnterpriseAI.Domain.Base;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Domain.Entities
{
    public class AgentTask : BaseEntity
    {
        public string TaskName { get; private set; }
        public string InputData { get; private set; }
        public string? OutputData { get; private set; }
        public AgentType AgentType { get; private set; }
        public WorkflowStatus Status { get; private set; }

        public AgentTask(string taskName, string inputData, AgentType agentType)
        {
            if (string.IsNullOrWhiteSpace(taskName))
                throw new ArgumentException("Task name cannot be empty.");

            if (string.IsNullOrWhiteSpace(inputData))
                throw new ArgumentException("Input data cannot be empty.");

            TaskName = taskName;
            InputData = inputData;
            AgentType = agentType;
            Status = WorkflowStatus.Pending;
        }

        public void Complete(string output)
        {
            if (string.IsNullOrWhiteSpace(output))
                throw new ArgumentException("Output cannot be empty.");

            OutputData = output;
            Status = WorkflowStatus.Completed;
            MarkAsUpdated();
        }

        public void Fail()
        {
            Status = WorkflowStatus.Failed;
            MarkAsUpdated();
        }
    }
}