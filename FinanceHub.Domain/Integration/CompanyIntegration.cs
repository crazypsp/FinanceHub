using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Integration
{
    /// <summary>
    /// Bir firmanın bir provider ile bağlantısı.
    /// Örn: Firma A - Garanti Prod, Firma A - Iyzico Test.
    /// </summary>
    public class CompanyIntegration : TenantEntity
    {
        public Guid ProviderId { get; set; }
        public IntegrationEnvironment Environment { get; set; }

        public string IntegrationName { get; set; } = default!;
        public bool IsActive { get; set; } = true;

        public DateTime? LastHealthCheckUtc { get; set; }

        public ICollection<CompanyIntegrationSecret> Secrets { get; set; } = new List<CompanyIntegrationSecret>();
        public ICollection<CompanyIntegrationScope> Scopes { get; set; } = new List<CompanyIntegrationScope>();
    }
}
