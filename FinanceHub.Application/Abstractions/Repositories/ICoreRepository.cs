using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Application.Abstractions.Repositories
{
    /// <summary>
    /// Dil seçimi için languageId çözmek gerekiyor.
    /// CultureName -> LanguageId mapping’i DB’den yapıyoruz (i18n).
    /// </summary>
    public interface ICoreRepository
    {
        Task<Guid> ResolveLanguageIdAsync(string cultureName, CancellationToken ct);
        Task<Guid> ResolveFallbackLanguageIdAsync(CancellationToken ct); // sistem default (örn en-US)
    }
}
