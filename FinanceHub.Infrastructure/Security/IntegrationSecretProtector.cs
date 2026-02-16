using FinanceHub.Application.Abstractions.Security;
using Microsoft.AspNetCore.DataProtection;

namespace FinanceHub.Infrastructure.Security;

public class IntegrationSecretProtector : IIntegrationSecretProtector
{
    private readonly IDataProtector _protector;
    public int CurrentVersion => 1;

    public IntegrationSecretProtector(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("FinanceHub.IntegrationSecrets.v1");
    }

    public string Encrypt(string plainText) => _protector.Protect(plainText);
    public string Decrypt(string encryptedText) => _protector.Unprotect(encryptedText);
}
