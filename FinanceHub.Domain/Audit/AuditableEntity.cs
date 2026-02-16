using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Audit
{
    /// <summary>
    /// Kurumsal standart base entity.
    /// - Audit alanları: Kim/Ne zaman oluşturdu-güncelledi
    /// - Soft delete: Fiziksel silme yerine IsDeleted ile mantıksal silme
    /// - RowVersion: Concurrency kontrolü (eş zamanlı güncellemelerde çakışma yakalama)
    /// </summary>
    public abstract class AuditableEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime CreatedAtUtc { get; set; }
        public Guid? CreatedByUserId { get; set; }

        public DateTime? UpdatedAtUtc { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        public bool IsDeleted { get; set; }

        /// <summary>
        /// SQL Server rowversion. EF Core concurrency token olarak konfigüre edilir.
        /// </summary>
        public byte[] RowVersion { get; set; } = default!;
    }
}
