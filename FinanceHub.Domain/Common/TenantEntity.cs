using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Common
{
    /// <summary>
    /// Multi-tenant mimari için temel entity.
    /// CompanyId, tüm şirket verisinin izolasyonu için kullanılır.
    /// </summary>
    public abstract class TenantEntity : AuditableEntity
    {
        public Guid CompanyId { get; set; }
    }
}
