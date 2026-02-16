using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Contracts.Ui
{
    public record FormDto(string FormKey, int Version, IReadOnlyList<FormFieldDto> Fields);

    public record FormFieldDto(
        string FieldKey,
        string DataType,
        bool IsRequired,
        int OrderNo,
        string Label,
        string? Placeholder,
        string? HelpText
    );
}
