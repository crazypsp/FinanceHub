using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Core
{
    /// <summary>
    /// Zaman dilimi kayıtları.
    /// Kurumsal öneri: IANA id saklamak (Europe/Belgrade).
    /// </summary>
    public class TimeZone : AuditableEntity
    {
        public string IanaId { get; set; } = default!;
        public string? WindowsId { get; set; }
    }
}
