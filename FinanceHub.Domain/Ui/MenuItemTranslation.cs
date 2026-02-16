using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Ui
{
    /// <summary>
    /// Menü çevirileri.
    /// Web tarafı seçilen dile göre bu text'i kullanır.
    /// </summary>
    public class MenuItemTranslation : AuditableEntity
    {
        public Guid MenuItemId { get; set; }
        public Guid LanguageId { get; set; }
        public string Text { get; set; } = default!;
    }
}
