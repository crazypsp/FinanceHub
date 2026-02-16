using FinanceHub.Domain.Audit;
using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Integration
{
    /// <summary>
    /// Sistemde desteklenen provider listesi.
    /// Ör: GARANTI (Bank), IYZICO (Payment), LOGO (Accounting)
    /// </summary>
    public class Provider : AuditableEntity
    {
        public IntegrationProviderType ProviderType { get; set; }
        public string ProviderKey { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public bool IsActive { get; set; } = true;
    }
}
