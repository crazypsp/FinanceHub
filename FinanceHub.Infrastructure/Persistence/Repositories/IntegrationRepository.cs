using FinanceHub.Application.Abstractions.Repositories;
using FinanceHub.Contracts.Integration;
using FinanceHub.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace FinanceHub.Infrastructure.Persistence.Repositories;

public class IntegrationRepository : IIntegrationRepository
{
    private readonly AppDbContext _db;
    public IntegrationRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ProviderDto>> GetProvidersAsync(int? providerType, CancellationToken ct)
    {
        var q = _db.Providers.AsNoTracking().Where(x => x.IsActive);

        if (providerType.HasValue)
            q = q.Where(x => (int)x.ProviderType == providerType.Value);

        return await q.OrderBy(x => x.DisplayName)
            .Select(x => new ProviderDto(x.Id, (int)x.ProviderType, x.ProviderKey, x.DisplayName))
            .ToListAsync(ct);
    }

    public async Task<CompanyIntegrationDto> CreateCompanyIntegrationAsync(Guid companyId, string providerKey, int env, string name, CancellationToken ct)
    {
        var provider = await _db.Providers.FirstOrDefaultAsync(x => x.ProviderKey == providerKey && x.IsActive, ct)
            ?? throw new InvalidOperationException($"Provider bulunamadı: {providerKey}");

        var entity = new Domain.Integration.CompanyIntegration
        {
            CompanyId = companyId,
            ProviderId = provider.Id,
            Environment = (IntegrationEnvironment)env,
            IntegrationName = name,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.CompanyIntegrations.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new CompanyIntegrationDto(entity.Id, provider.Id, provider.ProviderKey, provider.DisplayName, env, name, true);
    }

    public async Task EnsureIntegrationBelongsToCompanyAsync(Guid integrationId, Guid companyId, CancellationToken ct)
    {
        var ok = await _db.CompanyIntegrations.AsNoTracking()
            .AnyAsync(x => x.Id == integrationId && x.CompanyId == companyId && x.IsActive, ct);

        if (!ok) throw new UnauthorizedAccessException("Integration bu firmaya ait değil veya pasif.");
    }

    public async Task SetSecretAsync(Guid integrationId, string secretKey, string encryptedValue, int encVersion, Guid? userId, CancellationToken ct)
    {
        var s = await _db.CompanyIntegrationSecrets
            .FirstOrDefaultAsync(x => x.CompanyIntegrationId == integrationId && x.SecretKey == secretKey, ct);

        if (s is null)
        {
            s = new Domain.Integration.CompanyIntegrationSecret
            {
                CompanyIntegrationId = integrationId,
                SecretKey = secretKey,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.CompanyIntegrationSecrets.Add(s);
        }

        s.SecretValueEncrypted = encryptedValue;
        s.EncryptionVersion = encVersion;
        s.UpdatedAtUtc = DateTime.UtcNow;
        s.UpdatedByUserId = userId;

        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<IntegrationSecretStatusDto>> GetSecretStatusesAsync(Guid integrationId, CancellationToken ct)
    {
        var rows = await _db.CompanyIntegrationSecrets.AsNoTracking()
            .Where(x => x.CompanyIntegrationId == integrationId)
            .OrderBy(x => x.SecretKey)
            .Select(x => new
            {
                x.SecretKey,
                IsSet = x.SecretValueEncrypted != null && x.SecretValueEncrypted != "",
                UpdatedAtUtc = x.UpdatedAtUtc
            })
            .ToListAsync(ct);

        return rows
            .Select(x => new IntegrationSecretStatusDto(
                x.SecretKey,
                x.IsSet,
                x.UpdatedAtUtc == default ? (DateTime?)null : x.UpdatedAtUtc
            ))
            .ToList();
    }

}
