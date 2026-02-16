using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Core
{
    /// <summary>
    /// Ülke kaydı. Şirketin default kültür/para/zaman bilgileri için kullanılır.
    /// </summary>
    public class Country : AuditableEntity
    {
        public string Iso2 { get; set; } = default!;     // TR, RS, DE
        public string? Iso3 { get; set; }                // TUR, SRB, DEU
        public string Name { get; set; } = default!;

        public Guid DefaultLanguageId { get; set; }
        public Guid DefaultCurrencyId { get; set; }
        public Guid DefaultTimeZoneId { get; set; }
    }
}
