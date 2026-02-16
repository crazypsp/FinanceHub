using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Ui
{
    /// <summary>
    /// Menü ağacı.
    /// CompanyId null ise GLOBAL menü; dolu ise firma bazlı override.
    /// MenuKey: MENU.DASHBOARD gibi sabit anahtar.
    /// </summary>
    public class MenuItem : AuditableEntity
    {
        public Guid? CompanyId { get; set; }

        public string MenuKey { get; set; } = default!;
        public Guid? ParentId { get; set; }

        public string? Route { get; set; }
        public string? Icon { get; set; }

        public int SortOrder { get; set; }
        public string? PermissionKey { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<MenuItemTranslation> Translations { get; set; } = new List<MenuItemTranslation>();
    }
}
