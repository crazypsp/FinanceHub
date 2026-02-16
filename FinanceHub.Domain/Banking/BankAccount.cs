using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Banking
{
    /// <summary>
    /// Bir firmanın banka hesabı.
    /// ProviderIntegrationId: Hangi banka entegrasyonundan okunacak.
    /// </summary>
    public class BankAccount : TenantEntity
    {
        public Guid BankId { get; set; }
        public Guid ProviderIntegrationId { get; set; } // integration.CompanyIntegrations.Id
        public string Iban { get; set; } = default!;
        public string CurrencyCode { get; set; } = default!;
        public string? ExternalAccountId { get; set; }
    }
}
