using System;

namespace EnterpriseAI.Domain.ValueObjects
{
    public sealed class CostRecord
    {
        public decimal Amount { get; }
        public string Currency { get; }
        public DateTime RecordedAtUtc { get; }

        public CostRecord(decimal amount, string currency)
        {
            if (amount < 0)
                throw new ArgumentException("Cost cannot be negative.");

            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency is required.");

            Amount = amount;
            Currency = currency.ToUpperInvariant();
            RecordedAtUtc = DateTime.UtcNow;
        }
    }
}