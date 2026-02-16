using FinanceHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Integration
{
    /// <summary>
    /// Sanal pos webhook payloadlarını ham şekilde saklar.
    /// Kurumsal olarak "itiraz/inceleme" için gereklidir.
    /// </summary>
    public class WebhookEvent : TenantEntity
    {
        public Guid ProviderId { get; set; }
        public DateTime ReceivedAtUtc { get; set; }

        public bool SignatureValid { get; set; }
        public WebhookProcessStatus Status { get; set; } = WebhookProcessStatus.Pending;

        public string PayloadJson { get; set; } = default!;
        public string? LastError { get; set; }
    }
}
