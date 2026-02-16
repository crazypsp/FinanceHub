using FinanceHub.Contracts.Integration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Application.Abstractions.Repositories
{
    public interface IIntegrationRepository
    {
        Task<IReadOnlyList<ProviderDto>> GetProvidersAsync(int? providerType, CancellationToken ct);
        Task<CompanyIntegrationDto> CreateCompanyIntegrationAsync(Guid companyId, string providerKey, int env, string name, CancellationToken ct);

        Task EnsureIntegrationBelongsToCompanyAsync(Guid integrationId, Guid companyId, CancellationToken ct);

        Task SetSecretAsync(Guid integrationId, string secretKey, string encryptedValue, int encVersion, Guid? userId, CancellationToken ct);
        Task<IReadOnlyList<IntegrationSecretStatusDto>> GetSecretStatusesAsync(Guid integrationId, CancellationToken ct);
    }
}
