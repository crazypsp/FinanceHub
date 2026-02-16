using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Application.Abstractions.Context
{
    /// <summary>
    /// API request bazlı context.
    /// - CompanyId: multi-tenant izolasyon
    /// - UserId: audit için
    /// - Culture: localization için
    /// </summary>
    public interface ICurrentContext
    {
        Guid CompanyId { get; }
        Guid? UserId { get; }
        string CultureName { get; } // "tr-TR"
    }
}
