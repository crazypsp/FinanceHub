using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Application.Abstractions.Security
{
    /// <summary>
    /// Entegrasyon secret değerlerini şifrelemek/çözmek için.
    /// Uygulama katmanı sadece interface’i bilir, implementasyon Infrastructure’dadır.
    /// </summary>
    public interface IIntegrationSecretProtector
    {
        int CurrentVersion { get; }
        string Encrypt(string plainText);
        string Decrypt(string encryptedText);
    }
}
