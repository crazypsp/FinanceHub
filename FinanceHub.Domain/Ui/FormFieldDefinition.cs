using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Ui
{
    /// <summary>
    /// Bir form içindeki alan tanımı.
    /// FieldKey: FIELD.START_DATE gibi sabit anahtar.
    /// </summary>
    public class FormFieldDefinition : AuditableEntity
    {
        public Guid FormDefinitionId { get; set; }
        public string FieldKey { get; set; } = default!;
        public string DataType { get; set; } = default!;  // Date, Text, Select ...
        public bool IsRequired { get; set; }
        public int OrderNo { get; set; }

        public string? ValidationKey { get; set; }         // i18n için (opsiyonel)

        public ICollection<FormFieldTranslation> Translations { get; set; } = new List<FormFieldTranslation>();
    }
}
