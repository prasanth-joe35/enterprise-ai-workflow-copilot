using System;
using EnterpriseAI.Domain.Base;
using EnterpriseAI.Domain.Enums;

namespace EnterpriseAI.Domain.Entities
{
    /// <summary>
    /// Represents an AI-driven enterprise workflow.
    /// </summary>
    public class Workflow : BaseEntity
    {
        /// <summary>
        /// Title of the workflow.
        /// </summary>
        public string Title { get; private set; }

        /// <summary>
        /// Original user query or request.
        /// </summary>
        public string InputPrompt { get; private set; }

        /// <summary>
        /// AI generated response.
        /// </summary>
        public string? OutputResult { get; private set; }

        /// <summary>
        /// Current status of workflow.
        /// </summary>
        public WorkflowStatus Status { get; private set; }

        /// <summary>
        /// Constructor enforcing required fields.
        /// </summary>
        public Workflow(string title, string inputPrompt)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Workflow title cannot be empty.");

            if (string.IsNullOrWhiteSpace(inputPrompt))
                throw new ArgumentException("Input prompt cannot be empty.");

            Title = title;
            InputPrompt = inputPrompt;
            Status = WorkflowStatus.Pending;
        }

        /// <summary>
        /// Marks workflow as completed with AI result.
        /// </summary>
        public void Complete(string output)
        {
            if (string.IsNullOrWhiteSpace(output))
                throw new ArgumentException("Output cannot be empty.");

            OutputResult = output;
            Status = WorkflowStatus.Completed;
            MarkAsUpdated();
        }

        /// <summary>
        /// Marks workflow as failed.
        /// </summary>
        public void Fail()
        {
            Status = WorkflowStatus.Failed;
            MarkAsUpdated();
        }
    }
}