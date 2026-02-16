using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Contracts.Integration
{
    public record CompanyIntegrationDto(
    Guid Id,
    Guid ProviderId,
    string ProviderKey,
    string ProviderName,
    int Environment,
    string IntegrationName,
    bool IsActive
);

    public record CreateCompanyIntegrationRequest(
        string ProviderKey,          // "GARANTI", "IYZICO"
        int Environment,             // 1 Test, 2 Production
        string IntegrationName       // "Garanti Prod"
    );

    public record SetIntegrationSecretRequest(
        string SecretKey,            // "ApiUser", "ApiPassword", "MerchantId" ...
        string SecretValue           // UI'den gelen düz metin (API bunu şifreleyip DB'ye yazar)
    );

    /// <summary>
    /// UI'de secret’ların değerini göstermeyiz.
    /// Sadece hangi key set edilmiş, en son ne zaman güncellenmiş gibi bilgi döner.
    /// </summary>
    public record IntegrationSecretStatusDto(
        string SecretKey,
        bool IsSet,
        DateTime? UpdatedAtUtc
    );
}
