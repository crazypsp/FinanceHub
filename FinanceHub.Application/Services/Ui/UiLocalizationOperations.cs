using FinanceHub.Application.Abstractions.Context;
using FinanceHub.Application.Abstractions.Repositories;
using FinanceHub.Contracts.Ui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Application.Services.Ui
{/// <summary>
 /// UI'nin ihtiyaç duyduğu menu ve form çevirilerini getirir.
 /// Web (MVC) sayfa açıldığında jQuery ile bunu çağırıp ekrana basar.
 /// </summary>
    public class UiLocalizationOperations
    {
        private readonly ICurrentContext _ctx;
        private readonly ICoreRepository _coreRepo;
        private readonly IUiRepository _uiRepo;

        public UiLocalizationOperations(ICurrentContext ctx, ICoreRepository coreRepo, IUiRepository uiRepo)
        {
            _ctx = ctx;
            _coreRepo = coreRepo;
            _uiRepo = uiRepo;
        }

        public async Task<IReadOnlyList<MenuItemDto>> GetMenuAsync(CancellationToken ct)
        {
            // Dil çöz
            var langId = await TryResolveLanguage(ct);

            // Kurumsal yaklaşım: önce company override menüler, yoksa global menüler
            var companyMenu = await _uiRepo.GetMenuAsync(_ctx.CompanyId, langId, ct);
            if (companyMenu.Count > 0) return companyMenu;

            return await _uiRepo.GetMenuAsync(companyId: null, langId, ct);
        }

        public async Task<FormDto> GetFormAsync(string formKey, CancellationToken ct)
        {
            var langId = await TryResolveLanguage(ct);

            var form = await _uiRepo.GetFormAsync(formKey, langId, ct);
            if (form is not null) return form;

            // fallback dil ile tekrar dene
            var fallbackLangId = await _coreRepo.ResolveFallbackLanguageIdAsync(ct);
            form = await _uiRepo.GetFormAsync(formKey, fallbackLangId, ct);
            return form ?? throw new InvalidOperationException($"Form bulunamadı: {formKey}");
        }

        private async Task<Guid> TryResolveLanguage(CancellationToken ct)
        {
            try
            {
                return await _coreRepo.ResolveLanguageIdAsync(_ctx.CultureName, ct);
            }
            catch
            {
                return await _coreRepo.ResolveFallbackLanguageIdAsync(ct);
            }
        }
    }
}