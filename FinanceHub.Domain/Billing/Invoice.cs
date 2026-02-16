using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Billing
{
    public class Invoice : TenantEntity
    {
        public string InvoiceNo { get; set; } = default!;
        public string? CustomerName { get; set; }

        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = default!;
        public DateTime DueDateUtc { get; set; }

        public string? ExternalInvoiceId { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Open;

        public ICollection<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
    }
}
