using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Core
{
    /// <summary>
    /// Dil paketlerinin ana kaydı.
    /// CultureName: tr-TR, en-US gibi.
    /// UI çeviri tabloları LanguageId ile eşleşir.
    /// </summary>
    public class Language : AuditableEntity
    {
        public string CultureName { get; set; } = default!;
        public string TwoLetterIso { get; set; } = default!;
        public bool IsRtl { get; set; }
        public bool IsActive { get; set; } = true;

        public Guid? FallbackLanguageId { get; set; }
    }
}
