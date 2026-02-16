using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Ui
{
    /// <summary>
    /// Form alanı çevirileri.
    /// Label/Placeholder/HelpText seçilen dile göre döner.
    /// </summary>
    public class FormFieldTranslation : AuditableEntity
    {
        public Guid FormFieldDefinitionId { get; set; }
        public Guid LanguageId { get; set; }

        public string Label { get; set; } = default!;
        public string? Placeholder { get; set; }
        public string? HelpText { get; set; }
    }
}
