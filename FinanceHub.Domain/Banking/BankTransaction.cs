using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Banking
{
    /// <summary>
    /// Bankadan gelen tek bir hareket.
    /// UniqueHash: idempotent import için SHA256 hex(64) önerilir.
    /// </summary>
    public class BankTransaction : TenantEntity
    {
        public Guid BankAccountId { get; set; }

        public DateTime TxDateUtc { get; set; }
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = default!;

        public string Description { get; set; } = default!;
        public string? Counterparty { get; set; }
        public string? ReferenceNo { get; set; }

        public Guid? MatchedChartOfAccountId { get; set; }
        public int MatchConfidence { get; set; }

        public TransferStatus TransferStatus { get; set; } = TransferStatus.NotTransferred;
        public string? ExternalAccountingId { get; set; }

        public string UniqueHash { get; set; } = default!;
    }
}
