using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Core
{
    /// <summary>
    /// Kullanıcı bazında dil/para/zaman gibi ayarlar.
    /// Kullanıcı dil seçtiğinde bu tablo güncellenir.
    /// </summary>
    public class UserPreference : TenantEntity
    {
        public Guid UserId { get; set; }          // Identity UserId (Guid)
        public Guid LanguageId { get; set; }
        public Guid? TimeZoneId { get; set; }
        public Guid? CurrencyId { get; set; }
    }
}
