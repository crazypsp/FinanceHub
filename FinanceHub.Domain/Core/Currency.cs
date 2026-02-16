using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Core
{
    /// <summary>
    /// Para birimi. Çok ülke desteğinde kritik.
    /// </summary>
    public class Currency : AuditableEntity
    {
        public string Code { get; set; } = default!;    // TRY, EUR, USD
        public string Symbol { get; set; } = default!;  // ₺, €, $
        public int DecimalDigits { get; set; } = 2;
    }
}
