using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Ui
{
    /// <summary>
    /// Form tanımı (ör: bank tx filtre formu).
    /// Dinamik UI label/placeholder yönetimi için.
    /// </summary>
    public class FormDefinition : AuditableEntity
    {
        public string FormKey { get; set; } = default!;   // FORM.BANK_TX_FILTER
        public int Version { get; set; } = 1;
        public bool IsActive { get; set; } = true;

        public ICollection<FormFieldDefinition> Fields { get; set; } = new List<FormFieldDefinition>();
    }
}
