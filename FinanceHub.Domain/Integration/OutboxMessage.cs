using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Integration
{
    /// <summary>
    /// Outbox Pattern: entegrasyon işlemlerini güvenilir şekilde işlemek için.
    /// API içinde DB'ye yazılır; Worker ya da background job okuyup dış sisteme gönderir.
    /// </summary>
    public class OutboxMessage : TenantEntity
    {
        public DateTime OccurredAtUtc { get; set; }
        public string Type { get; set; } = default!;         // "PostAccountingTransaction"
        public string PayloadJson { get; set; } = default!;

        public DateTime? ProcessedAtUtc { get; set; }
        public int RetryCount { get; set; }
        public string? LastError { get; set; }
    }
}
