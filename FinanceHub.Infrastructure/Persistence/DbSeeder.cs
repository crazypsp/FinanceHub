using FinanceHub.Domain.Core;
using FinanceHub.Domain.Ui;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Infrastructure.Persistence;

/// <summary>
/// İlk kurulum seed.
/// - Dil, ülke, para birimi
/// - Örnek menü + çevirileri
/// - Banka hareketleri filtre formu + alan çevirileri
///
/// Not: Seed "idempotent" yazıldı: varsa tekrar eklemez.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        // ---- Languages ----
        var tr = await db.Languages.FirstOrDefaultAsync(x => x.CultureName == "tr-TR", ct);
        var en = await db.Languages.FirstOrDefaultAsync(x => x.CultureName == "en-US", ct);

        if (tr is null)
        {
            tr = new Language { CultureName = "tr-TR", TwoLetterIso = "tr", IsRtl = false, IsActive = true, CreatedAtUtc = DateTime.UtcNow };
            db.Languages.Add(tr);
        }
        if (en is null)
        {
            en = new Language { CultureName = "en-US", TwoLetterIso = "en", IsRtl = false, IsActive = true, CreatedAtUtc = DateTime.UtcNow };
            db.Languages.Add(en);
        }
        await db.SaveChangesAsync(ct);

        // ---- Currencies ----
        await EnsureCurrency(db, "TRY", "₺", 2, ct);
        await EnsureCurrency(db, "EUR", "€", 2, ct);
        await EnsureCurrency(db, "USD", "$", 2, ct);

        // ---- TimeZones ----
        await EnsureTimeZone(db, "Europe/Istanbul", "Turkey Standard Time", ct);
        await EnsureTimeZone(db, "Europe/Belgrade", "Central Europe Standard Time", ct);

        // ---- Countries ----
        var tryId = await db.Currencies.Where(x => x.Code == "TRY").Select(x => x.Id).FirstAsync(ct);
        var eurId = await db.Currencies.Where(x => x.Code == "EUR").Select(x => x.Id).FirstAsync(ct);
        var istTzId = await db.TimeZones.Where(x => x.IanaId == "Europe/Istanbul").Select(x => x.Id).FirstAsync(ct);
        var belTzId = await db.TimeZones.Where(x => x.IanaId == "Europe/Belgrade").Select(x => x.Id).FirstAsync(ct);

        await EnsureCountry(db, "TR", "TUR", "Türkiye", tr.Id, tryId, istTzId, ct);
        await EnsureCountry(db, "RS", "SRB", "Sırbistan", tr.Id, eurId, belTzId, ct);

        // ---- Menü seed (GLOBAL) ----
        var dashboardMenu = await EnsureMenu(db, companyId: null, "MENU.DASHBOARD", null, "/Dashboard/Index", "feather icon-home", 1, "PERM.DASHBOARD", ct);
        await EnsureMenuTranslation(db, dashboardMenu.Id, tr.Id, "Dashboard", ct);
        await EnsureMenuTranslation(db, dashboardMenu.Id, en.Id, "Dashboard", ct);

        var bankTxMenu = await EnsureMenu(db, null, "MENU.BANK_TX", null, "/BankTransactions/Index", "feather icon-credit-card", 2, "PERM.BANK_TX_VIEW", ct);
        await EnsureMenuTranslation(db, bankTxMenu.Id, tr.Id, "Banka Hareketleri", ct);
        await EnsureMenuTranslation(db, bankTxMenu.Id, en.Id, "Bank Transactions", ct);

        var reportsMenu = await EnsureMenu(db, null, "MENU.REPORTS", null, "/Reports/Index", "feather icon-file-text", 3, "PERM.REPORTS", ct);
        await EnsureMenuTranslation(db, reportsMenu.Id, tr.Id, "Raporlar", ct);
        await EnsureMenuTranslation(db, reportsMenu.Id, en.Id, "Reports", ct);

        // ---- Form seed: Bank tx filtre formu ----
        var form = await db.FormDefinitions.FirstOrDefaultAsync(x => x.FormKey == "FORM.BANK_TX_FILTER", ct);
        if (form is null)
        {
            form = new FormDefinition { FormKey = "FORM.BANK_TX_FILTER", Version = 1, IsActive = true, CreatedAtUtc = DateTime.UtcNow };
            db.FormDefinitions.Add(form);
            await db.SaveChangesAsync(ct);
        }

        var bankField = await EnsureFormField(db, form.Id, "FIELD.BANK_ACCOUNT", "Select", true, 1, ct);
        await EnsureFormFieldTranslation(db, bankField.Id, tr.Id, "Banka Hesabı", "Banka hesabı seçiniz", null, ct);
        await EnsureFormFieldTranslation(db, bankField.Id, en.Id, "Bank Account", "Select bank account", null, ct);

        var startField = await EnsureFormField(db, form.Id, "FIELD.START_DATE", "Date", true, 2, ct);
        await EnsureFormFieldTranslation(db, startField.Id, tr.Id, "Başlangıç Tarihi", "Tarih seçiniz", null, ct);
        await EnsureFormFieldTranslation(db, startField.Id, en.Id, "Start Date", "Select date", null, ct);

        var endField = await EnsureFormField(db, form.Id, "FIELD.END_DATE", "Date", true, 3, ct);
        await EnsureFormFieldTranslation(db, endField.Id, tr.Id, "Bitiş Tarihi", "Tarih seçiniz", null, ct);
        await EnsureFormFieldTranslation(db, endField.Id, en.Id, "End Date", "Select date", null, ct);

        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureCurrency(AppDbContext db, string code, string symbol, int digits, CancellationToken ct)
    {
        if (await db.Currencies.AnyAsync(x => x.Code == code, ct)) return;
        db.Currencies.Add(new Currency { Code = code, Symbol = symbol, DecimalDigits = digits, CreatedAtUtc = DateTime.UtcNow });
        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureTimeZone(AppDbContext db, string iana, string? windows, CancellationToken ct)
    {
        if (await db.TimeZones.AnyAsync(x => x.IanaId == iana, ct)) return;
        db.TimeZones.Add(new FinanceHub.Domain.Core.TimeZone { IanaId = iana, WindowsId = windows, CreatedAtUtc = DateTime.UtcNow });
        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureCountry(AppDbContext db, string iso2, string iso3, string name, Guid langId, Guid curId, Guid tzId, CancellationToken ct)
    {
        if (await db.Countries.AnyAsync(x => x.Iso2 == iso2, ct)) return;
        db.Countries.Add(new Country
        {
            Iso2 = iso2,
            Iso3 = iso3,
            Name = name,
            DefaultLanguageId = langId,
            DefaultCurrencyId = curId,
            DefaultTimeZoneId = tzId,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);
    }

    private static async Task<MenuItem> EnsureMenu(AppDbContext db, Guid? companyId, string key, Guid? parentId, string route, string icon, int sort, string perm, CancellationToken ct)
    {
        var item = await db.MenuItems.FirstOrDefaultAsync(x => x.CompanyId == companyId && x.MenuKey == key, ct);
        if (item is not null) return item;

        item = new MenuItem
        {
            CompanyId = companyId,
            MenuKey = key,
            ParentId = parentId,
            Route = route,
            Icon = icon,
            SortOrder = sort,
            PermissionKey = perm,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.MenuItems.Add(item);
        await db.SaveChangesAsync(ct);
        return item;
    }

    private static async Task EnsureMenuTranslation(AppDbContext db, Guid menuItemId, Guid languageId, string text, CancellationToken ct)
    {
        if (await db.MenuItemTranslations.AnyAsync(x => x.MenuItemId == menuItemId && x.LanguageId == languageId, ct)) return;

        db.MenuItemTranslations.Add(new MenuItemTranslation
        {
            MenuItemId = menuItemId,
            LanguageId = languageId,
            Text = text,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);
    }

    private static async Task<FormFieldDefinition> EnsureFormField(AppDbContext db, Guid formId, string fieldKey, string type, bool req, int order, CancellationToken ct)
    {
        var f = await db.FormFieldDefinitions.FirstOrDefaultAsync(x => x.FormDefinitionId == formId && x.FieldKey == fieldKey, ct);
        if (f is not null) return f;

        f = new FormFieldDefinition
        {
            FormDefinitionId = formId,
            FieldKey = fieldKey,
            DataType = type,
            IsRequired = req,
            OrderNo = order,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.FormFieldDefinitions.Add(f);
        await db.SaveChangesAsync(ct);
        return f;
    }

    private static async Task EnsureFormFieldTranslation(AppDbContext db, Guid fieldId, Guid langId, string label, string? placeholder, string? help, CancellationToken ct)
    {
        if (await db.FormFieldTranslations.AnyAsync(x => x.FormFieldDefinitionId == fieldId && x.LanguageId == langId, ct)) return;

        db.FormFieldTranslations.Add(new FormFieldTranslation
        {
            FormFieldDefinitionId = fieldId,
            LanguageId = langId,
            Label = label,
            Placeholder = placeholder,
            HelpText = help,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);
    }
}
