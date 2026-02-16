using FinanceHub.Application.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Infrastructure.Persistence.Repositories;

public class CoreRepository : ICoreRepository
{
    private readonly AppDbContext _db;
    public CoreRepository(AppDbContext db) => _db = db;

    public async Task<Guid> ResolveLanguageIdAsync(string cultureName, CancellationToken ct)
    {
        var lang = await _db.Languages.AsNoTracking()
            .Where(x => x.CultureName == cultureName && x.IsActive)
            .Select(x => new { x.Id })
            .FirstOrDefaultAsync(ct);

        if (lang is null) throw new InvalidOperationException("Language not found");
        return lang.Id;
    }

    public async Task<Guid> ResolveFallbackLanguageIdAsync(CancellationToken ct)
    {
        // Kurumsal default: en-US yoksa ilk aktif dil
        var en = await _db.Languages.AsNoTracking()
            .Where(x => x.CultureName == "en-US" && x.IsActive)
            .Select(x => new { x.Id })
            .FirstOrDefaultAsync(ct);

        if (en is not null) return en.Id;

        return await _db.Languages.AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => x.Id)
            .FirstAsync(ct);
    }
}
