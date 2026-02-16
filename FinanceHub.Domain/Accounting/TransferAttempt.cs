using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Accounting
{
    /// <summary>
    /// Bir bank transaction’ın muhasebe sistemine aktarım denemeleri.
    /// Kurumsal izlenebilirlik için zorunlu.
    /// </summary>
    public class TransferAttempt : TenantEntity
    {
        public Guid BankTransactionId { get; set; }
        public DateTime AttemptedAtUtc { get; set; }
        public string Result { get; set; } = default!; // OK/FAIL
        public string? ErrorMessage { get; set; }
        public string? ExternalId { get; set; }
    }
}
