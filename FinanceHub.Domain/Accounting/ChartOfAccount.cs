using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Accounting
{
    public class ChartOfAccount : TenantEntity
    {
        public string AccountCode { get; set; } = default!;
        public string AccountName { get; set; } = default!;
        public string? ExternalAccountId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
