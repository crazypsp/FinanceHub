using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Accounting
{
    /// <summary>
    /// Banka açıklamasına göre hesap kodu eşleştirme kuralları.
    /// Priority düşük olan önce çalışır.
    /// </summary>
    public class MappingRule : TenantEntity
    {
        public int Priority { get; set; } = 100;
        public MappingRuleType RuleType { get; set; }
        public string Pattern { get; set; } = default!;
        public Guid TargetChartOfAccountId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
