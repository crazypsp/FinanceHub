using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Banking
{
    public class Bank : AuditableEntity
    {
        public string Name { get; set; } = default!;
        public string? ProviderKey { get; set; } // GARANTI/ISBANK gibi (opsiyonel)
    }
}
