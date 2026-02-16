using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Billing
{
    public class Payment : TenantEntity
    {
        public Guid InvoiceId { get; set; }
        public Guid ProviderIntegrationId { get; set; } // hangi sanal pos?
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = default!;

        public DateTime PaidAtUtc { get; set; }
        public string? GatewayRef { get; set; }          // provider ref
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    }
}
