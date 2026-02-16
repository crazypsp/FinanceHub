using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Contracts.Ui
{
    public record MenuItemDto(
    Guid Id,
    string MenuKey,
    string Text,
    Guid? ParentId,
    string? Route,
    string? Icon,
    int SortOrder
);
}
