using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection;

namespace FinanceHub.Infrastructure.Security;

/// <summary>
/// Provider credential’larını DB'de güvenli saklamak için kullanılır.
/// - Encrypt: düz metni şifreler
/// - Decrypt: şifreli metni çözer
///
/// NOT: SecretValueEncrypted alanına ASLA düz metin yazılmaz.
/// </summary>
public interface IIntegrationSecretProtector
{
    string Encrypt(string plainText);
    string Decrypt(string encryptedText);
    int CurrentVersion { get; }
}

public class IntegrationSecretProtector : IIntegrationSecretProtector
{
    private readonly IDataProtector _protector;
    public int CurrentVersion => 1;

    public IntegrationSecretProtector(IDataProtectionProvider provider)
    {
        // Purpose string: projeye özel, değiştirmeyin.
        _protector = provider.CreateProtector("FinanceHub.IntegrationSecrets.v1");
    }

    public string Encrypt(string plainText)
        => _protector.Protect(plainText);

    public string Decrypt(string encryptedText)
        => _protector.Unprotect(encryptedText);
}
