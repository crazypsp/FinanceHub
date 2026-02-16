using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Core
{
    /// <summary>
    /// Sisteme giriş yapan firmanın ana kaydı.
    /// Multi-tenant izolasyon CompanyId üzerinden yürür.
    /// </summary>
    public class Company : AuditableEntity
    {
        public string Name { get; set; } = default!;
        public string? TaxNo { get; set; }

        public Guid CountryId { get; set; }
        public Guid CurrencyId { get; set; }
        public Guid TimeZoneId { get; set; }
        public Guid DefaultLanguageId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
