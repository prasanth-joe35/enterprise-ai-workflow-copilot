using System;
using EnterpriseAI.Domain.Base;

namespace EnterpriseAI.Domain.Entities
{
    public class KnowledgeDocument : BaseEntity
    {
        public string Title { get; private set; }
        public string Content { get; private set; }
        public string Source { get; private set; }

        public KnowledgeDocument(string title, string content, string source)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Content cannot be empty.");

            Title = title;
            Content = content;
            Source = source;
        }

        public void UpdateContent(string newContent)
        {
            if (string.IsNullOrWhiteSpace(newContent))
                throw new ArgumentException("Content cannot be empty.");

            Content = newContent;
            MarkAsUpdated();
        }
    }
}