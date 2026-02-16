using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Contracts.Integration
{
    public record ProviderDto(Guid Id, int ProviderType, string ProviderKey, string DisplayName);
}
