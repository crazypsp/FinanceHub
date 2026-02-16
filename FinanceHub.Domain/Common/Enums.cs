using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Domain.Common
{
    public enum IntegrationProviderType
    {
        Bank = 1,
        Payment = 2,
        Accounting = 3
    }

    public enum IntegrationEnvironment
    {
        Test = 1,
        Production = 2
    }

    public enum TransferStatus
    {
        NotTransferred = 0,
        Queued = 1,
        Transferred = 2,
        Failed = 3
    }

    public enum MappingRuleType
    {
        Exact = 1,
        Contains = 2,
        Regex = 3
    }

    public enum WebhookProcessStatus
    {
        Pending = 0,
        Processed = 1,
        Failed = 2
    }

    public enum InvoiceStatus
    {
        Open = 0,
        Paid = 1,
        Cancelled = 2
    }

    public enum PaymentStatus
    {
        Pending = 0,
        Succeeded = 1,
        Failed = 2,
        Refunded = 3
    }
}
