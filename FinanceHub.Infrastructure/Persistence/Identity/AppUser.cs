using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Infrastructure.Persistence.Identity
{
    /// <summary>
    /// Identity user.
    /// CompanyId burada tutulur ki kullanıcının hangi firmaya bağlı olduğu net olsun.
    /// </summary>
    public class AppUser : IdentityUser<Guid>
    {
        public Guid CompanyId { get; set; }
        public string? FullName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
