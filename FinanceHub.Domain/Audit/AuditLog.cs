using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Audit
{
    /// <summary>
    /// Kritik aksiyonlar için audit trail.
    /// Örn: mapping değişti, secret güncellendi, transfer denendi.
    /// </summary>
    public class AuditLog : TenantEntity
    {
        public Guid? UserId { get; set; }
        public string Action { get; set; } = default!;
        public string Entity { get; set; } = default!;
        public string? EntityId { get; set; }
        public string DataJson { get; set; } = "{}";
        public DateTime CreatedAtUtc { get; set; }
    }
}
