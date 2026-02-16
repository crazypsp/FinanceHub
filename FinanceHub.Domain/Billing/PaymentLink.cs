using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Billing
{
    /// <summary>
    /// Ödeme linki güvenliği:
    /// - Token düz metin saklanmaz; sadece TokenHash (SHA256) saklanır.
    /// </summary>
    public class PaymentLink : TenantEntity
    {
        public Guid InvoiceId { get; set; }

        public string TokenHash { get; set; } = default!; // 64 hex önerilir
        public DateTime ExpiresAtUtc { get; set; }
        public bool IsUsed { get; set; }
    }
}
