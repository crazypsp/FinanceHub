using FinanceHub.Contracts.Ui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Application.Abstractions.Repositories
{
    public interface IUiRepository
    {
        Task<IReadOnlyList<MenuItemDto>> GetMenuAsync(Guid? companyId, Guid languageId, CancellationToken ct);
        Task<FormDto?> GetFormAsync(string formKey, Guid languageId, CancellationToken ct);
    }
}
