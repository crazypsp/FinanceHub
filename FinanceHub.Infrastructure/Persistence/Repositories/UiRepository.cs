using FinanceHub.Application.Abstractions.Repositories;
using FinanceHub.Contracts.Ui;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Infrastructure.Persistence.Repositories;

public class UiRepository : IUiRepository
{
    private readonly AppDbContext _db;
    public UiRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<MenuItemDto>> GetMenuAsync(Guid? companyId, Guid languageId, CancellationToken ct)
    {
        // Menü + translation join
        var query =
            from m in _db.MenuItems.AsNoTracking()
            join t in _db.MenuItemTranslations.AsNoTracking()
                on m.Id equals t.MenuItemId
            where m.CompanyId == companyId
                  && m.IsActive
                  && t.LanguageId == languageId
            orderby m.SortOrder
            select new MenuItemDto(m.Id, m.MenuKey, t.Text, m.ParentId, m.Route, m.Icon, m.SortOrder);

        return await query.ToListAsync(ct);
    }

    public async Task<FormDto?> GetFormAsync(string formKey, Guid languageId, CancellationToken ct)
    {
        var form = await _db.FormDefinitions.AsNoTracking()
            .Where(x => x.FormKey == formKey && x.IsActive)
            .Select(x => new { x.Id, x.FormKey, x.Version })
            .FirstOrDefaultAsync(ct);

        if (form is null) return null;

        var fieldsQuery =
            from f in _db.FormFieldDefinitions.AsNoTracking()
            join tr in _db.FormFieldTranslations.AsNoTracking()
                on f.Id equals tr.FormFieldDefinitionId
            where f.FormDefinitionId == form.Id && tr.LanguageId == languageId
            orderby f.OrderNo
            select new FormFieldDto(
                f.FieldKey,
                f.DataType,
                f.IsRequired,
                f.OrderNo,
                tr.Label,
                tr.Placeholder,
                tr.HelpText
            );

        var fields = await fieldsQuery.ToListAsync(ct);
        return new FormDto(form.FormKey, form.Version, fields);
    }
}
