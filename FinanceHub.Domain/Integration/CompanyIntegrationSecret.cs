using FinanceHub.Domain.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Integration
{
    /// <summary>
    /// Provider credential’ları (API user/password, clientId/secret, merchantId vb.)
    /// SecretValueEncrypted asla düz metin tutulmaz.
    /// EncryptionVersion ile ileride şifreleme algoritması değişse bile yönetilebilir.
    /// </summary>
    public class CompanyIntegrationSecret : AuditableEntity
    {
        public Guid CompanyIntegrationId { get; set; }

        public string SecretKey { get; set; } = default!;
        public string SecretValueEncrypted { get; set; } = default!;
        public int EncryptionVersion { get; set; } = 1;

        public DateTime UpdatedAtUtc { get; set; }
    }
}
