using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Integration
{
    /// <summary>
    /// (Opsiyonel) Entegrasyonun hangi işlevleri kullanacağını sınırlar.
    /// Ör: BANK_TX_READ, PAYMENT_CREATE
    /// </summary>
    public class CompanyIntegrationScope : AuditableEntity
    {
        public Guid CompanyIntegrationId { get; set; }
        public string Scope { get; set; } = default!;
        public bool IsEnabled { get; set; } = true;
    }
}
