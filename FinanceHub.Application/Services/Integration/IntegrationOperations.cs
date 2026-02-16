using FinanceHub.Application.Abstractions.Context;
using FinanceHub.Application.Abstractions.Repositories;
using FinanceHub.Application.Abstractions.Security;
using FinanceHub.Contracts.Integration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Application.Services.Integration
{
    /// <summary>
    /// Firma bazında banka / sanal pos / muhasebe entegrasyon kayıtlarının yönetimi.
    /// - Integration oluşturma
    /// - Secret set etme (şifreleyerek)
    /// - Secret durumlarını listeleme (değeri göstermeden)
    /// </summary>
    public class IntegrationOperations
    {
        private readonly ICurrentContext _ctx;
        private readonly IIntegrationRepository _repo;
        private readonly IIntegrationSecretProtector _protector;

        public IntegrationOperations(ICurrentContext ctx, IIntegrationRepository repo, IIntegrationSecretProtector protector)
        {
            _ctx = ctx;
            _repo = repo;
            _protector = protector;
        }

        public Task<IReadOnlyList<ProviderDto>> GetProvidersAsync(int? providerType, CancellationToken ct)
            => _repo.GetProvidersAsync(providerType, ct);

        public Task<CompanyIntegrationDto> CreateAsync(CreateCompanyIntegrationRequest req, CancellationToken ct)
            => _repo.CreateCompanyIntegrationAsync(_ctx.CompanyId, req.ProviderKey, req.Environment, req.IntegrationName, ct);

        public async Task SetSecretAsync(Guid integrationId, SetIntegrationSecretRequest req, CancellationToken ct)
        {
            // Multi-tenant güvenlik: bu integration login olan şirkete ait mi?
            await _repo.EnsureIntegrationBelongsToCompanyAsync(integrationId, _ctx.CompanyId, ct);

            var encrypted = _protector.Encrypt(req.SecretValue);
            await _repo.SetSecretAsync(integrationId, req.SecretKey, encrypted, _protector.CurrentVersion, _ctx.UserId, ct);
        }

        public async Task<IReadOnlyList<IntegrationSecretStatusDto>> GetSecretStatusesAsync(Guid integrationId, CancellationToken ct)
        {
            await _repo.EnsureIntegrationBelongsToCompanyAsync(integrationId, _ctx.CompanyId, ct);
            return await _repo.GetSecretStatusesAsync(integrationId, ct);
        }
    }

}
