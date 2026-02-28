using System;

namespace EnterpriseAI.Domain.Base
{
    /// <summary>
    /// Base entity class for all domain entities.
    /// Provides common properties used across the system.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// Primary unique identifier.
        /// Using Guid for distributed system safety.
        /// </summary>
        public Guid Id { get; protected set; } = Guid.NewGuid();

        /// <summary>
        /// UTC timestamp when entity was created.
        /// </summary>
        public DateTime CreatedAtUtc { get; protected set; } = DateTime.UtcNow;

        /// <summary>
        /// UTC timestamp when entity was last updated.
        /// </summary>
        public DateTime? UpdatedAtUtc { get; protected set; }

        /// <summary>
        /// Updates the modification timestamp.
        /// Should be called when entity changes.
        /// </summary>
        public void MarkAsUpdated()
        {
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }
}