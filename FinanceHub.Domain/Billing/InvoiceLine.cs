using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Billing
{
    public class InvoiceLine : TenantEntity
    {
        public Guid InvoiceId { get; set; }
        public string Description { get; set; } = default!;
        public decimal LineAmount { get; set; }
    }
}
